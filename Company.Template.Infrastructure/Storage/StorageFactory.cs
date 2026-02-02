using Company.Template.Application.Common;
using Company.Template.Application.Interfaces;
using Company.Template.Infrastructure.Services;
using Company.Template.Infrastructure.Servives;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Company.Template.Infrastructure.Storage
{
    public static class StorageFactory
    {
        public static IStorageService Create(
            IServiceProvider sp,
            IConfiguration config)
        {
            var provider = Enum.Parse<StorageProvider>(
                config["Storage:Provider"]!);

            return provider switch
            {
                StorageProvider.Local =>
                    sp.GetRequiredService<FileStorageService>(),

                StorageProvider.AzureBlob =>
                    sp.GetRequiredService<BlobStorageService>(),

                StorageProvider.AwsS3 =>
                    sp.GetRequiredService<S3StorageService>(),

                _ => throw new NotSupportedException()
            };
        }
    }
}