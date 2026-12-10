using Azure.Storage.Queues;
using DocumentManagement.Application.DTOs;
using DocumentManagement.Application.Interfaces;
using System.Text.Json;

namespace DocumentManagement.Infrastructure.Storage
{
    public sealed class AzureQueueStorageService(QueueClient _queueClient) : IQueueStorageService
    {
        public async Task SendAsync<T>(
      T message,
      CancellationToken cancellationToken)
        {
            await _queueClient.CreateIfNotExistsAsync(
                cancellationToken: cancellationToken);

            var jsonMessage = JsonSerializer.Serialize(message);

            await _queueClient.SendMessageAsync(
                jsonMessage,
                cancellationToken: cancellationToken);
        }

        public async Task<QueueMessageDto?> ReceiveAsync(CancellationToken cancellationToken)
        {
            await _queueClient.CreateIfNotExistsAsync(cancellationToken: cancellationToken);
            var response = await _queueClient.ReceiveMessageAsync(cancellationToken: cancellationToken);
            var message = response.Value;
            if (message is null)
            {
                return null;
            }

            return new QueueMessageDto(
                message.MessageId,
                message.PopReceipt,
                message.MessageText
            );
        }
        public async Task DeleteAsync(string messageId, string popReceipt, CancellationToken cancellationToken)
        {
            await _queueClient.DeleteMessageAsync(
                messageId,
                popReceipt,
                cancellationToken);

        }


    }
}
