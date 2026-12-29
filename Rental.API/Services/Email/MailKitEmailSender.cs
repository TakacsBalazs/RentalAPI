using MailKit;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Options;
using MimeKit;

namespace Rental.API.Services.Email
{
    public class MailKitEmailSender : IEmailSender
    {
        private readonly SmtpOptions smtpOptions;
        public MailKitEmailSender(IOptions<SmtpOptions> smtpOptions)
        {
            this.smtpOptions = smtpOptions.Value;
        }

        public async Task SendAsync(string to, string subject, string body)
        {
            var message = new MimeMessage();
            message.From.Add(MailboxAddress.Parse(smtpOptions.From));
            message.To.Add(MailboxAddress.Parse(to));
            message.Subject = subject;
            message.Body = new TextPart("plain") { Text = body };

            using var client = new SmtpClient();
            await client.ConnectAsync(smtpOptions.Host, smtpOptions.Port, SecureSocketOptions.StartTls);

            if (!string.IsNullOrWhiteSpace(smtpOptions.UserName))
            {
                await client.AuthenticateAsync(smtpOptions.UserName, smtpOptions.Password);
            }

            await client.SendAsync(message);
            await client.DisconnectAsync(true);
        }
    }
}
