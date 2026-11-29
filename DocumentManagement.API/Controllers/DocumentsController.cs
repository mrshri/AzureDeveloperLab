using DocumentManagement.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace DocumentManagement.API.Controllers
{
    [Route("api/documents")]
    [ApiController]
    public class DocumentsController : ControllerBase
    {
        private readonly IFileStorageService _storageService;
        private const long MaxFileSize = 10 * 1024 * 1024;

        public DocumentsController(
            IFileStorageService storageService)
        {
            _storageService = storageService;
        }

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

            // Never use the client-provided filename as the Blob name.
            var blobName = $"{Guid.NewGuid():N}{extension}";

            var contentType = string.IsNullOrWhiteSpace(file.ContentType)
                ? "application/octet-stream"
                : file.ContentType;

            await using var stream = file.OpenReadStream();

            await _storageService.UploadAsync(
                stream,
                blobName,
                contentType,
                cancellationToken);

            return Ok(new
            {
                Message = "File uploaded successfully.",
                FileName = blobName,
                OriginalFileName = Path.GetFileName(file.FileName),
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
