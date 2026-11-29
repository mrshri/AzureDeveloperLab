using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;
using DocumentManagement.Application.Interfaces;

namespace DocumentManagement.Infrastructure.Storage
{
    public sealed class AzureBlobStorageService : IFileStorageService
    {
        private readonly BlobServiceClient _client;
        private const string ContainerName = "documents";

        public AzureBlobStorageService(BlobServiceClient blobServiceClient)
        {
            //var connectionString =
            //    configuration.GetConnectionString("AzureStorage");

            //_client = new BlobServiceClient(connectionString);
            _client = blobServiceClient;
        }

        public async Task UploadAsync(
            Stream file,
            string fileName,
            string contentType,
            CancellationToken cancellationToken)
        {
            var container =
                _client.GetBlobContainerClient(ContainerName);

            await container.CreateIfNotExistsAsync(
                cancellationToken: cancellationToken);

            var blob = container.GetBlobClient(fileName);
            var options = new BlobUploadOptions
            {
              HttpHeaders = new BlobHttpHeaders
              {
                  ContentType = contentType
              }
            };

            await blob.UploadAsync(
                file,
                options,
                cancellationToken);

            //return blob.Uri.ToString();
        }

        public async Task<Stream> DownloadAsync(
            string fileName,
            CancellationToken cancellationToken)
        {
            var container =
                _client.GetBlobContainerClient(ContainerName);

            var blob = container.GetBlobClient(fileName);

            var response =
                await blob.DownloadStreamingAsync(
                    cancellationToken: cancellationToken);

            return response.Value.Content;
        }

        public async Task DeleteAsync(
            string fileName,
            CancellationToken cancellationToken)
        {
            var container =
                _client.GetBlobContainerClient(ContainerName);

            var blob = container.GetBlobClient(fileName);

            await blob.DeleteIfExistsAsync(
                cancellationToken: cancellationToken);
        }
    }
}
