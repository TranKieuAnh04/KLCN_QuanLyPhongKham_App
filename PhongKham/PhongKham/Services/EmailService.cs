using System;
using System.Net;
using System.Net.Mail;
using System.Threading.Tasks;

public class EmailService
{
    private readonly string _smtpHost;
    private readonly int _smtpPort;
    private readonly string _smtpUser;
    private readonly string _smtpPass;
    private readonly bool _enableSsl;

    public EmailService(string smtpHost, int smtpPort, string smtpUser, string smtpPass, bool enableSsl = true)
    {
        _smtpHost = smtpHost;
        _smtpPort = smtpPort;
        _smtpUser = smtpUser;
        _smtpPass = smtpPass;
        _enableSsl = enableSsl;
    }

    public async Task SendEmailAsync(string toEmail, string subject, string body)
    {
        using (var message = new MailMessage())
        {
            message.From = new MailAddress(_smtpUser);
            message.To.Add(toEmail);
            message.Subject = subject;
            message.Body = body;
            message.IsBodyHtml = false;

            using (var client = new SmtpClient(_smtpHost, _smtpPort))
            {
                client.EnableSsl = _enableSsl;
                client.Credentials = new NetworkCredential(_smtpUser, _smtpPass);
                // SmtpClient.SendMailAsync exists in full .NET, otherwise call Task.Run
                await client.SendMailAsync(message);
            }
        }
    }
}
