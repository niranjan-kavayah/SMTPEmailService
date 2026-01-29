using SMTPAPIApplicationTest.Models;

namespace SMTPAPIApplicationTest.Interfaces
{
    public interface IEmailService
    {
        Task SendAsync(EmailMessage message, CancellationToken ct = default);
    }
}
