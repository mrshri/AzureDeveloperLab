using DocumentManagement.Application.DTOs;
using DocumentManagement.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace DocumentManagement.API.Controllers
{
    [Route("api/queue")]
    [ApiController]
    public class QueueController(IQueueStorageService _queueStorageService) : ControllerBase
    {

        [HttpPost("send")]
        public async Task<IActionResult> Send([FromBody] QueueMessageRequestDTO request,
     CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(request.EventType))
                return BadRequest("EventType is required.");

            if (string.IsNullOrWhiteSpace(request.DocumentId))
                return BadRequest("DocumentId is required.");

            await _queueStorageService.SendAsync(request, cancellationToken);

            return Ok(new
            {
                Message = "JSON event published successfully."
            });
        }

        [HttpGet("receive")]
        public async Task<IActionResult> Receive(CancellationToken cancellationToken)
        {
            var message = await _queueStorageService.ReceiveAsync(cancellationToken);

            if (message is null)
            {
                return NoContent();
            }

            return Ok(message);
        }

        [HttpDelete("messageId")]
        public async Task<IActionResult> Delete(string messageId, [FromQuery] string popReceipt, CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(popReceipt))
            {
                return BadRequest("Pop Receipt is required.");
            }

            await _queueStorageService.DeleteAsync(messageId, popReceipt, cancellationToken);

            return NoContent();
        }
    }
}
