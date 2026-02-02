using Azure.Storage.Blobs;
using Company.Template.Application.Interfaces;
using Microsoft.Extensions.Configuration;

namespace Company.Template.Infrastructure.Servives
{
    public class BlobStorageService : IStorageService
    {
        private readonly BlobContainerClient _container;

        public BlobStorageService(IConfiguration config)
        {
            var client = new BlobServiceClient(
                config["Storage:Azure:ConnectionString"]);

            _container = client.GetBlobContainerClient(
                config["Storage:Azure:Container"]);

            _container.CreateIfNotExists();
        }

        public async Task<string> UploadAsync(
            Stream fileStream,
            string fileName,
            string contentType,
            string? folder = null)
        {
            var blobName = folder is null
                ? fileName
                : $"{folder}/{fileName}";

            var blob = _container.GetBlobClient(blobName);
            await blob.UploadAsync(fileStream, overwrite: true);

            return blob.Uri.ToString();
        }

        public async Task DeleteAsync(string filePath)
        {
            await _container.DeleteBlobIfExistsAsync(filePath);
        }

        public async Task<Stream> GetAsync(string filePath)
        {
            var blob = _container.GetBlobClient(filePath);
            var response = await blob.DownloadAsync();
            return response.Value.Content;
        }
    }
}
