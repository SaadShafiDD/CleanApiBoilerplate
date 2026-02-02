using Company.Template.Domain.Common;

namespace Company.Template.Domain.Entities
{
    public class User : BaseEntity
    {
        public string Username { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string PasswordHash { get; set; } = null!;
        public string Role { get; set; } = "Admin";

        // Forget password fields
        public string? PasswordResetOtpHash { get; set; }
        public DateTime? PasswordResetOtpExpiry { get; set; }
    }
}