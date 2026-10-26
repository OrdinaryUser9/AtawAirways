using AtawAirwaysApplication.Application.Abstractions.Services;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Mail;
using System.Text;

namespace AtawAirwaysApplication.Infrastructure.Services;

public class EmailService(IConfiguration configuration) : IEmailService
{
    public async Task SendEmail(string toEmail, string subject, string body, CancellationToken cancellationToken = default)
    {
        using var client = new SmtpClient("smtp.gmail.com", 587);

        client.Credentials = new NetworkCredential(configuration["Email:SenderEmail"], configuration["Email:Password"]);
        client.EnableSsl = true;

        using var message = new MailMessage
        {
            From = new MailAddress(configuration["Email:SenderEmail"]!, configuration["Email:SenderName"]!),
            Subject = subject,
            Body = body,
            IsBodyHtml = true
        };

        message.To.Add(toEmail);

        await client.SendMailAsync(message, cancellationToken);
    }
}
