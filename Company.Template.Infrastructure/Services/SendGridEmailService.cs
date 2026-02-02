using Company.Template.Application.Interfaces;
using Microsoft.Extensions.Configuration;
using SendGrid;
using SendGrid.Helpers.Mail;
using System.Net.Mail;

namespace Company.Template.Infrastructure.Services
{
    public class SendGridEmailService : IEmailService
    {
        private readonly IConfiguration _config;

        public SendGridEmailService(IConfiguration config) => _config = config;

        public async Task SendAsync(string to, string subject, string body)
        {
            var apiKey = _config["Email:SendGrid:ApiKey"];
            var client = new SendGridClient(apiKey);
            var from = new EmailAddress("noreply@myapp.com", "MyApp");
            var msg = MailHelper.CreateSingleEmail(from, new EmailAddress(to), subject, body, body);
            await client.SendEmailAsync(msg);
        }
    }
}