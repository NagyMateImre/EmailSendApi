using MailKit;
using MailKit.Net.Smtp;
using MimeKit;
using MimeKit.Text;
using SendEmailApi.Models.DTOs;
using SendEmailApi.Services.Interfaces;
using System.Net.Mail;

namespace SendEmailApi.Services
{
    public class Send : ISend
    {
        private readonly IConfiguration _configuration;

        public Send(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public void SendMail(SendMailDTO sendMailDTO)
        {
            var email = new MimeMessage();

            email.From.Add(MailboxAddress.Parse(_configuration.GetSection("EmailSettings:EmailUserName").Value!));
            email.To.Add(MailboxAddress.Parse(sendMailDTO.To));
            email.Subject = sendMailDTO.Subject;
            email.Body = new TextPart(TextFormat.Html) { Text = sendMailDTO.Body };

            using var smtp = new MailKit.Net.Smtp.SmtpClient();

            smtp.Connect(
                _configuration.GetSection("EmailSettings:EmailHost").Value!,
                587,
                MailKit.Security.SecureSocketOptions.StartTls
                );

            smtp.Authenticate(
                _configuration.GetSection("EmailSettings:EmailUserName").Value!,
                _configuration.GetSection("EmailSettings:EmailPassword").Value!
                );

            smtp.Send(email);

            smtp.Disconnect(true);
        }
    }
}
