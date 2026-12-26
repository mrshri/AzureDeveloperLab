using DocumentManagement.Application.DTOs;
using DocumentManagement.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace DocumentManagement.API.Controllers
{
    [Route("api/documents")]
    [ApiController]
    public class DocumentsController(IFileStorageService _storageService,
        IQueueStorageService _queueService,
        ILogger<DocumentsController> _logger
        ) : ControllerBase
    {

        private const long MaxFileSize = 10 * 1024 * 1024;



        [HttpPost("upload")]
        [Consumes("multipart/form-data")]
        [RequestSizeLimit(MaxFileSize + 64 * 1024)]
        [RequestFormLimits(MultipartBodyLengthLimit = MaxFileSize)]
        public async Task<IActionResult> Upload(
        IFormFile? file,
        CancellationToken cancellationToken)
        {
            if (file is null || file.Length == 0)
            {
                return BadRequest("Please select a valid file.");
            }

            if (file.Length > MaxFileSize)
            {
                return BadRequest("Maximum file size is 10 MB.");
            }

            var extension = Path.GetExtension(file.FileName);

            var documentId = Guid.NewGuid().ToString("N");
            // Never use the client-provided filename as the Blob name.
            var blobName = $"{Guid.NewGuid():N}{extension}";

            var originalFileName = Path.GetFileName(file.FileName);

            var contentType = string.IsNullOrWhiteSpace(file.ContentType)
                ? "application/octet-stream"
                : file.ContentType;

            // Step 1: Upload file to Blob Storage.
            await using var stream = file.OpenReadStream();

            await _storageService.UploadAsync(
                stream,
                blobName,
                contentType,
                cancellationToken);

            // Step 2: Create document uploaded event.
            var documentEvent = new DocumentUploadedEvent(
                EventId: Guid.NewGuid().ToString("N"),
                DocumentId: documentId,
                FileName: originalFileName,
                BlobName: blobName,
                ContentType: contentType,
                UploadedAt: DateTimeOffset.UtcNow
            );

            try
            {
                // Step 3: Publish JSON event to Queue Storage.
                await _queueService.SendAsync(
                    documentEvent,
                    cancellationToken);
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Failed to publish document upload event for {DocumentId}.",
                    documentId);

                // Step 4: Compensating action - delete uploaded Blob.
                try
                {
                    await _storageService.DeleteAsync(
                        blobName,
                        CancellationToken.None);
                }
                catch (Exception cleanupException)
                {
                    _logger.LogCritical(
                        cleanupException,
                        "Failed to delete Blob {BlobName} after queue publishing failed.",
                        blobName);
                }

                return StatusCode(
                    StatusCodes.Status503ServiceUnavailable,
                    "Document upload could not be completed because event publishing failed.");
            }

            return Ok(new
            {
                Message = "File uploaded and event published successfully.",
                DocumentId = documentId,
                EventId = documentEvent.EventId,
                FileName = blobName,
                OriginalFileName = originalFileName,
                FileSize = file.Length,
                ContentType = contentType
            });
        }


        [HttpGet("{fileName}")]
        public async Task<IActionResult> Download(
            string fileName,
            CancellationToken cancellationToken)
        {
            try
            {
                var stream = await _storageService.DownloadAsync(
                    fileName,
                    cancellationToken);

                return File(
                    stream,
                    "application/octet-stream",
                    fileName);
            }
            catch (Azure.RequestFailedException ex)
                when (ex.Status == 404)
            {
                return NotFound("File not found.");
            }
        }

        [HttpDelete("{fileName}")]
        public async Task<IActionResult> Delete(
            string fileName,
            CancellationToken cancellationToken)
        {
            await _storageService.DeleteAsync(
                fileName,
                cancellationToken);

            return Ok("File deleted successfully.");
        }
    }
}
