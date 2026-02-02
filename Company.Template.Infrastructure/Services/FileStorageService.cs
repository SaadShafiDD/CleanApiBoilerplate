using Company.Template.Application.Interfaces;
using Microsoft.Extensions.Configuration;

namespace Company.Template.Infrastructure.Services
{
    public class FileStorageService : IStorageService
    {
        private readonly string _basePath;

        public FileStorageService(IConfiguration config)
        {
            _basePath = config["Storage:Local:BasePath"] ?? "uploads";
            Directory.CreateDirectory(_basePath);
        }

        public async Task<string> UploadAsync(
            Stream fileStream,
            string fileName,
            string contentType,
            string? folder = null)
        {
            var path = folder is null
                ? _basePath
                : Path.Combine(_basePath, folder);

            Directory.CreateDirectory(path);

            var fullPath = Path.Combine(path, fileName);

            using var stream = File.Create(fullPath);
            await fileStream.CopyToAsync(stream);

            return fullPath;
        }

        public Task DeleteAsync(string filePath)
        {
            if (File.Exists(filePath))
                File.Delete(filePath);

            return Task.CompletedTask;
        }

        public Task<Stream> GetAsync(string filePath)
        {
            Stream stream = File.OpenRead(filePath);
            return Task.FromResult(stream);
        }
    }
}
