namespace Company.Template.Application.Interfaces
{
    public interface IAuthService
    {
        Task<string> GenerateJwtTokenAsync(int userId, string role);
        Task<bool> ValidateUserAsync(string username, string password);
    }
}