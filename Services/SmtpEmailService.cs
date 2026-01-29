using Microsoft.Extensions.Options;
using SMTPAPIApplicationTest.Interfaces;
using SMTPAPIApplicationTest.Models;
using System.Net;
using System.Net.Mail;

namespace SMTPAPIApplicationTest.Services
{
    public class SmtpEmailService : IEmailService
    {
        private readonly SmtpOptions _smtp;

        public SmtpEmailService(IOptions<SmtpOptions> smtpOptions)
        {
            _smtp = smtpOptions.Value;
        }

        public async Task SendAsync(EmailMessage message, CancellationToken ct = default)
        {
            using var smtpClient = new SmtpClient(_smtp.Host, _smtp.Port)
            {
                EnableSsl = _smtp.EnableSsl,
                Credentials = new NetworkCredential(_smtp.UserName, _smtp.Password)
            };

            using var mail = new MailMessage
            {
                From = new MailAddress(_smtp.FromAddress, _smtp.FromName),
                Subject = message.Subject,
                Body = message.BodyHtml,
                IsBodyHtml = true
            };

            mail.To.Add(message.To);

            // SmtpClient.SendMailAsync does not accept CancellationToken
            await smtpClient.SendMailAsync(mail);
        }
    }
}
