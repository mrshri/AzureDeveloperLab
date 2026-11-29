namespace DocumentManagement.Application.Interfaces
{
    public interface IFileStorageService
    {
        Task UploadAsync(Stream file, string fileName, string contentType, CancellationToken cancellationToken);
        Task<Stream> DownloadAsync(string fileName, CancellationToken cancellationToken);

        Task DeleteAsync(string fileName, CancellationToken cancellationToken);
    }
}
