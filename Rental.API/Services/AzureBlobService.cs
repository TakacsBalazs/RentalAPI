using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;
using Azure.Storage.Sas;
using Rental.API.Common;

namespace Rental.API.Services
{
    public class AzureBlobService : IAzureBlobService
    {
        private readonly BlobServiceClient blobServiceClient;
        public AzureBlobService(BlobServiceClient blobServiceClient)
        {
            this.blobServiceClient = blobServiceClient;
        }

        public async Task<Result<string>> UploadAsync(Stream stream, string fileName, string folderName, string contentType)
        {
            var container = blobServiceClient.GetBlobContainerClient(folderName);

            await container.CreateIfNotExistsAsync();

            string blobName = $"{Guid.NewGuid()}_{fileName}";

            var blobClient = container.GetBlobClient(blobName);

            await blobClient.UploadAsync(stream, new BlobUploadOptions
            {
                HttpHeaders = new BlobHttpHeaders { ContentType = contentType }
            });

            return Result<string>.Success(blobName);
        }

        public async Task DeleteAsync(string folderName, string blobName)
        {
            var container = blobServiceClient.GetBlobContainerClient(folderName);

            var blobClient = container.GetBlobClient(blobName);
            
            await blobClient.DeleteIfExistsAsync();
        }

        public string GetProtectedUrl(string folderName, string blobName)
        {
            var container = blobServiceClient.GetBlobContainerClient(folderName);
            var blobClient = container.GetBlobClient(blobName);

            var sasBuilder = new BlobSasBuilder
            {
                BlobContainerName = container.Name,
                BlobName = blobClient.Name,
                Resource = "b",
                ExpiresOn = DateTimeOffset.UtcNow.AddMinutes(10)
            };

            sasBuilder.SetPermissions(BlobAccountSasPermissions.Read);

            Uri sasUri = blobClient.GenerateSasUri(sasBuilder);

            return sasUri.ToString();
        }    

    }
}
