using DocumentManagement.Application.DTOs;
using DocumentManagement.Application.Interfaces;
using System.Text.Json;

namespace DocumentManagement.API.BackgroundServices
{
    public class DocumentQueueWorker(IServiceScopeFactory _scopeFactory,
        ILogger<DocumentQueueWorker> _logger) : BackgroundService
    {
        private static readonly TimeSpan PollingInterval =
       TimeSpan.FromSeconds(5);


        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("Document Quesu Worker started.");


            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    using var scope = _scopeFactory.CreateScope();
                    var queueService = scope.ServiceProvider
                        .GetRequiredService<IQueueStorageService>();
                    var message = await queueService.ReceiveAsync(stoppingToken);

                    if (message is null)
                    {
                        await Task.Delay(PollingInterval, stoppingToken);
                        continue;
                    }

                    await ProcessMessageAsync(message,
                    queueService,
                    scope.ServiceProvider,
                    stoppingToken);
                }
                catch (OperationCanceledException)
                when (stoppingToken.IsCancellationRequested)
                {
                    break;
                }
                catch (Exception ex)
                {
                    _logger.LogError(
                        ex,
                        "Unexpected error in Document Queue Worker.");

                    await Task.Delay(
                        PollingInterval,
                        stoppingToken);
                }

                _logger.LogInformation("Document Queue Worker stopped.");


            }
        }

        private async Task ProcessMessageAsync(QueueMessageDto message,
            IQueueStorageService queueService, IServiceProvider serviceProvider,
            CancellationToken cancellationToken)
        {
            try
            {
                // 1. Deserialize queue message.
                var documentEvent =
                    JsonSerializer.Deserialize<DocumentUploadedEvent>(
                        message.Body,
                        new JsonSerializerOptions
                        {
                            PropertyNameCaseInsensitive = true
                        });

                if (documentEvent is null ||
                    string.IsNullOrWhiteSpace(documentEvent.EventId) ||
                    string.IsNullOrWhiteSpace(documentEvent.BlobName))
                {
                    throw new InvalidOperationException(
                        "Invalid document upload event.");
                }

                _logger.LogInformation(
                    "Processing document event {EventId} for document {DocumentId}.",
                    documentEvent.EventId,
                    documentEvent.DocumentId);

                // 2. Retrieve document from Blob Storage.
                var fileStorage = serviceProvider
                    .GetRequiredService<IFileStorageService>();

                await using var documentStream =
                    await fileStorage.DownloadAsync(
                        documentEvent.BlobName,
                        cancellationToken);

                // 3. Read the document to verify Blob retrieval.
                await documentStream.CopyToAsync(
                    Stream.Null,
                    cancellationToken);

                _logger.LogInformation(
                    "Document {DocumentId} retrieved successfully. Blob: {BlobName}",
                    documentEvent.DocumentId,
                    documentEvent.BlobName);

                // 4. Delete message only after successful processing.
                await queueService.DeleteAsync(
                    message.MessageId,
                    message.PopReceipt,
                    cancellationToken);

                _logger.LogInformation(
                    "Queue message deleted successfully. EventId: {EventId}",
                    documentEvent.EventId);
            }
            catch (OperationCanceledException)
                when (cancellationToken.IsCancellationRequested)
            {
                throw;
            }
            catch (Exception ex)
            {
                // Do not delete failed messages.
                // Queue Storage makes them visible again after
                // the visibility timeout expires.
                _logger.LogError(
                    ex,
                    "Failed to process queue message {MessageId}. It will be retried.",
                    message.MessageId);
            }
        }
    }
    
}
