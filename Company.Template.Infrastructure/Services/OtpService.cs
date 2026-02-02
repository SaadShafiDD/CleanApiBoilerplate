using System.Security.Cryptography;

namespace Company.Template.Infrastructure.Services
{
    public static class OtpService
    {
        public static string GenerateOtp()
        {
            return RandomNumberGenerator
                .GetInt32(100000, 999999)
                .ToString();
        }
    }
}