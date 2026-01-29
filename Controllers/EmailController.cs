using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SMTPAPIApplicationTest.Interfaces;
using SMTPAPIApplicationTest.Models;

namespace SMTPAPIApplicationTest.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmailController : ControllerBase
    {
        private readonly IEmailService _emailService;

        public EmailController(IEmailService emailService)
        {
            _emailService = emailService;
        }

        [HttpPost("send-test-email")]
        public async Task<IActionResult> SendTest()
        {
            await _emailService.SendAsync(new EmailMessage
            {
                To = "niranjanra@kavayahsolutions.com",
                Subject = "SMTP Test",
                BodyHtml = "<h2>Hello from .NET 9 SMTP</h2>"
            });

            return Ok("Email Sent");
        }
    }
}
