using System.Net;
using System.Net.Mail;
using Company.Template.Application.Interfaces;
using Microsoft.Extensions.Configuration;

namespace Company.Template.Infrastructure.Services
{
    public class SmtpEmailService : IEmailService
    {
        private readonly IConfiguration _config;

        public SmtpEmailService(IConfiguration config) => _config = config;

        public async Task SendAsync(string to, string subject, string body)
        {
            var smtpSection = _config.GetSection("Email:SMTP");
            var client = new SmtpClient(smtpSection["Host"], int.Parse(smtpSection["Port"]))
            {
                Credentials = new NetworkCredential(smtpSection["Username"], smtpSection["Password"]),
                EnableSsl = true
            };

            var mail = new MailMessage(smtpSection["Username"], to, subject, body);
            await client.SendMailAsync(mail);
        }
    }
}