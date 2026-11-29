using DocumentManagement.Application.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace DocumentManagement.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DocumentsController : ControllerBase
    {
        private readonly IFileStorageService _storageService;

        public DocumentsController(
            IFileStorageService storageService)
        {
            _storageService = storageService;
        }

        [HttpPost("upload")]
        public async Task<IActionResult> Upload(
            IFormFile file,
            CancellationToken cancellationToken)
        {
            if (file == null || file.Length == 0)
                return BadRequest("Please select a file.");

            // Generate a unique blob name
            var fileName =
                $"{Guid.NewGuid()}_{Path.GetFileName(file.FileName)}";

            await using var stream = file.OpenReadStream();

            await _storageService.UploadAsync(
                stream,
                fileName,
                cancellationToken);

            return Ok(new
            {
                Message = "File uploaded successfully",
                FileName = fileName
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
