using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using Company.Template.Application.Interfaces;

namespace Company.Template.Infrastructure.Services
{
    public class JwtAuthService : IAuthService
    {
        private readonly IConfiguration _config;

        public JwtAuthService(IConfiguration config)
        {
            _config = config;
        }

        public Task<bool> ValidateUserAsync(string username, string password)
        {
            // TODO: real validation via DB
            return Task.FromResult(true);
        }

        public Task<string> GenerateJwtTokenAsync(int userId, string role)
        {
            var key = Encoding.UTF8.GetBytes(_config["Auth:Jwt:Key"]);
            var token = new JwtSecurityToken(
                issuer: _config["Auth:Jwt:Issuer"],
                audience: _config["Auth:Jwt:Audience"],
                claims: new[] { new Claim("id", userId.ToString()), new Claim(ClaimTypes.Role, role) },
                expires: DateTime.UtcNow.AddMinutes(double.Parse(_config["Auth:Jwt:ExpiryMinutes"])),
                signingCredentials: new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256)
            );

            return Task.FromResult(new JwtSecurityTokenHandler().WriteToken(token));
        }
    }
}