namespace DocumentManagement.Application.DTOs
{
    public sealed record DocumentUploadedEvent(
    string EventId,
    string DocumentId,
    string FileName,
    string BlobName,
    string ContentType,
    DateTimeOffset UploadedAt
    );
}
