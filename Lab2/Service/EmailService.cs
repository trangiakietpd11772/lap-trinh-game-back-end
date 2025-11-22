using Microsoft.Extensions.Options;
using Lab2.Models;
using MimeKit;
using MailKit.Net.Smtp;

namespace Lab2.Service
{
    public interface IEmailService
    {
        Task SendEmailAsync(string toEmail, string subject, string message);
        
    }
    public class EmailService : IEmailService
    {
        private readonly EmailSettings _emailSetting;

        public EmailService(IOptions<EmailSettings> emailSetting)
        {
            _emailSetting = emailSetting.Value;
        }
        public async Task SendEmailAsync(string toEmail, string subject, string message)
        {
            var emailMessage = new MimeMessage();
            emailMessage.From.Add(new MailboxAddress(_emailSetting.SenderName, _emailSetting.SenderEmail));
            emailMessage.To.Add(MailboxAddress.Parse(toEmail));
            emailMessage.Subject = subject;
            emailMessage.Body = new TextPart("plain")
            {
                Text = message
            };
            using(var client = new SmtpClient())
            {
                await client.ConnectAsync(_emailSetting.SmtpServer, _emailSetting.SmtpPort, 
                    MailKit.Security.SecureSocketOptions.StartTls);
                await client.AuthenticateAsync(_emailSetting.Username, _emailSetting.Password);
                await client.SendAsync(emailMessage);
                await client.DisconnectAsync(true);
            }
        }
    }
}
