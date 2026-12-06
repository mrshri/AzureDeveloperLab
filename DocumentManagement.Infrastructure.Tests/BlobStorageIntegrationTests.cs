using Azure;
using Azure.Storage.Blobs;
using DocumentManagement.Infrastructure.Configuration;
using DocumentManagement.Infrastructure.Storage;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using System.Text;

namespace DocumentManagement.Infrastructure.Tests
{
    public class BlobStorageIntegrationTests
    {
        [Fact]
        public async Task UploadDownloadDelete_ShouldWorkAgainstFloci()
        {
            //Arrange
            var configuration = new ConfigurationBuilder()
                .AddUserSecrets<BlobStorageIntegrationTests>()
                .Build();

            var connectionString =
                configuration.GetConnectionString("AzureStorage")
                ?? Environment.GetEnvironmentVariable("AZURE_STORAGE_CONNECTION_STRING");

            Assert.False(
                string.IsNullOrWhiteSpace(connectionString),
                "Set ConnectionStrings:AzureStorage in user secrets or AZURE_STORAGE_CONNECTION_STRING.");

            var blobServiceClient =
                new BlobServiceClient(connectionString!);

            var storageOptions = Options.Create(
      new AzureStorageOptions
      {
          ConnectionString = connectionString!,
          ContainerName = "documents"
      });

            var storageService = new AzureBlobStorageService(
                blobServiceClient,
                storageOptions);

            var blobName = $"test-{Guid.NewGuid():N}.txt";

            const string originalContent = "Hello from .NET 10 and Floci!";
            const string updatedContent = "Updated blob content.";

            try
            {
                // Act 1: Upload
                await using (var uploadStream = new MemoryStream(
                    Encoding.UTF8.GetBytes(originalContent)))
                {
                    await storageService.UploadAsync(
                        uploadStream,
                        blobName,
                        "text/plain",
                        CancellationToken.None);
                }

                // Act 2: Download and verify
                await using (var downloadStream =
                    await storageService.DownloadAsync(
                        blobName,
                        CancellationToken.None))
                {
                    using var reader = new StreamReader(downloadStream);

                    var actualContent = await reader.ReadToEndAsync();

                    Assert.Equal(originalContent, actualContent);
                }

                // Act 3: Verify overwrite
                await using (var updatedStream = new MemoryStream(
                    Encoding.UTF8.GetBytes(updatedContent)))
                {
                    await storageService.UploadAsync(
                        updatedStream,
                        blobName,
                        "text/plain",
                        CancellationToken.None);
                }

                await using (var updatedDownload =
                    await storageService.DownloadAsync(
                        blobName,
                        CancellationToken.None))
                {
                    using var reader = new StreamReader(updatedDownload);

                    var actualContent = await reader.ReadToEndAsync();

                    Assert.Equal(updatedContent, actualContent);
                }

                // Act 4: Delete
                await storageService.DeleteAsync(
                    blobName,
                    CancellationToken.None);

                // Assert: Deleted blob should return 404
                var exception = await Assert.ThrowsAsync<RequestFailedException>(
                    async () =>
                    {
                        await using var stream =
                            await storageService.DownloadAsync(
                                blobName,
                                CancellationToken.None);
                    });

                Assert.Equal(404, exception.Status);
            }
            finally
            {
                // Cleanup, even if an assertion fails
                await storageService.DeleteAsync(
                    blobName,
                    CancellationToken.None);
            }

        }
    }
}
