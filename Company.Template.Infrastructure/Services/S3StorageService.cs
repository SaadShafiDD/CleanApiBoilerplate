using Amazon.S3;
using Amazon.S3.Model;
using Company.Template.Application.Interfaces;
using Microsoft.Extensions.Configuration;

namespace Company.Template.Infrastructure.Services
{
    public class S3StorageService : IStorageService
    {
        private readonly IAmazonS3 _s3;
        private readonly string _bucket;

        public S3StorageService(IConfiguration config)
        {
            _s3 = new AmazonS3Client();
            _bucket = config["Storage:S3:Bucket"];
        }

        public async Task<string> UploadAsync(
            Stream fileStream,
            string fileName,
            string contentType,
            string? folder = null)
        {
            var key = folder is null
                ? fileName
                : $"{folder}/{fileName}";

            var request = new PutObjectRequest
            {
                BucketName = _bucket,
                Key = key,
                InputStream = fileStream,
                ContentType = contentType
            };

            await _s3.PutObjectAsync(request);
            return key;
        }

        public async Task DeleteAsync(string filePath)
        {
            await _s3.DeleteObjectAsync(_bucket, filePath);
        }

        public async Task<Stream> GetAsync(string filePath)
        {
            var response = await _s3.GetObjectAsync(_bucket, filePath);
            return response.ResponseStream;
        }
    }
}
