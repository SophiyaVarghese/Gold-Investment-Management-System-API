using GoldRateAPI.Interfaces;
using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;
using System.Net.Mail;

namespace GoldRateAPI.Services
{
    public class EmailService : IEmailService
    {
        private readonly IConfiguration _configuration;

        public EmailService(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public async Task SendEmailAsync(
            string toEmail, string subject, string body)
        {
            try
            {
                var email = new MimeMessage();

                email.From.Add(new MailboxAddress(
                                _configuration["Email:SenderName"] ?? "Gold Rate Lock-In",
                                _configuration["Email:From"] ?? string.Empty));

                email.To.Add(MailboxAddress.Parse(toEmail));
                email.Subject = subject;

                email.Body = new TextPart("html")
                {
                    Text = body
                };

                using var smtp = new MailKit.Net.Smtp.SmtpClient();

                await smtp.ConnectAsync(
                    _configuration["Email:Host"] ?? "smtp.gmail.com",
                    int.Parse(_configuration["Email:Port"] ?? "587"),
                    SecureSocketOptions.Auto);

                await smtp.AuthenticateAsync(
                    _configuration["Email:From"] ?? string.Empty,
                    _configuration["Email:Password"] ?? string.Empty);

                await smtp.SendAsync(email);
                await smtp.DisconnectAsync(true);
            }
            catch (Exception ex)
            {
                
                Console.WriteLine($"EMAIL ERROR: {ex.Message}");
                Console.WriteLine($"DETAILS: {ex.InnerException?.Message}");
                throw; 
            }
            
        }
    }
}