using Azure.Storage.Blobs;
using DocumentManagement.Application.Interfaces;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Text;

namespace DocumentManagement.Infrastructure.Storage
{
    public class AzureBlobStorageService : IFileStorageService
    {
        private readonly BlobServiceClient _client;
        private const string ContainerName = "documents";

        public AzureBlobStorageService(
            IConfiguration configuration)
        {
            var connectionString =
                configuration.GetConnectionString("AzureStorage");

            _client = new BlobServiceClient(connectionString);
        }

        public async Task<string> UploadAsync(
            Stream file,
            string fileName,
            CancellationToken cancellationToken)
        {
            var container =
                _client.GetBlobContainerClient(ContainerName);

            await container.CreateIfNotExistsAsync(
                cancellationToken: cancellationToken);

            var blob = container.GetBlobClient(fileName);

            await blob.UploadAsync(
                file,
                overwrite: true,
                cancellationToken);

            return blob.Uri.ToString();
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
