using System.Net;
using System.Net.Mail;

namespace erp.Services;

public interface IEmailService
{
    Task<(bool success, string error)> SendEmailAsync(string email, string subject, string message);
}

public class EmailService : IEmailService
{
    private readonly IConfiguration _config;

    public EmailService(IConfiguration config)
    {
        _config = config;
    }

    public async Task<(bool success, string error)> SendEmailAsync(string email, string subject, string message)
    {
        var smtpServer = _config["EmailSettings:SmtpServer"];
        var port = int.Parse(_config["EmailSettings:Port"] ?? "587");
        var senderEmail = _config["EmailSettings:SenderEmail"];
        var senderName = _config["EmailSettings:SenderName"];
        var password = _config["EmailSettings:Password"];

        if (string.IsNullOrEmpty(smtpServer) || string.IsNullOrEmpty(senderEmail) || string.IsNullOrEmpty(password))
        {
            return (false, "Email configuration is missing values.");
        }

        try 
        {
            var smtpClient = new SmtpClient(smtpServer)
            {
                Port = port,
                Credentials = new NetworkCredential(senderEmail, password),
                EnableSsl = true,
            };

            var mailMessage = new MailMessage
            {
                From = new MailAddress(senderEmail!, senderName),
                Subject = subject,
                Body = message,
                IsBodyHtml = true,
            };
            mailMessage.To.Add(email);

            await smtpClient.SendMailAsync(mailMessage);
            return (true, null);
        }
        catch (Exception ex)
        {
            string error = $"Error: {ex.Message}";
            if (ex.InnerException != null)
            {
                error += $" | Inner: {ex.InnerException.Message}";
            }
            return (false, error);
        }
    }
}
