using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;
using DocumentManagement.Application.Interfaces;
using DocumentManagement.Infrastructure.Configuration;
using Microsoft.Extensions.Options;

namespace DocumentManagement.Infrastructure.Storage
{
    public sealed class AzureBlobStorageService : IFileStorageService
    {
        private readonly BlobServiceClient _client;
        private readonly string _containerName;

        public AzureBlobStorageService(BlobServiceClient blobServiceClient,
            IOptions<AzureStorageOptions> options)
        {
            _client = blobServiceClient;
            _containerName = options.Value.ContainerName;
        }

        public async Task UploadAsync(
            Stream file,
            string fileName,
            string contentType,
            CancellationToken cancellationToken)
        {
            var container =
                _client.GetBlobContainerClient(_containerName);

            await container.CreateIfNotExistsAsync(
                cancellationToken: cancellationToken);

            var blob = container.GetBlobClient(fileName);

            var uploadOptions = new BlobUploadOptions
            {
              HttpHeaders = new BlobHttpHeaders
              {
                  ContentType = contentType
              }
            };

            await blob.UploadAsync(
                file,
                uploadOptions,
                cancellationToken);

            //return blob.Uri.ToString();
        }

        public async Task<Stream> DownloadAsync(
            string fileName,
            CancellationToken cancellationToken)
        {
            var container =
                _client.GetBlobContainerClient(_containerName);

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
                _client.GetBlobContainerClient(_containerName);

            var blob = container.GetBlobClient(fileName);

            await blob.DeleteIfExistsAsync(
                cancellationToken: cancellationToken);
        }
    }
}
