namespace DocumentManagement.Application.DTOs
{
    public sealed record QueueMessageDto
    (
        string MessageId,
        string PopReceipt,
        string Body
    );
}
