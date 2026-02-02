namespace Company.Template.Application.Interfaces
{
    public interface IStorageService
    {
        Task<string> UploadAsync(
            Stream fileStream,
            string fileName,
            string contentType,
            string? folder = null);

        Task DeleteAsync(string filePath);

        Task<Stream> GetAsync(string filePath);
    }
}