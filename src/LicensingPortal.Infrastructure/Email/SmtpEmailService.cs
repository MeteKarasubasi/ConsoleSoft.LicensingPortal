using System.Net;
using System.Net.Mail;
using LicensingPortal.Application.Interfaces;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace LicensingPortal.Infrastructure.Email;

public class SmtpEmailService : IEmailService
{
    private readonly IConfiguration _configuration;
    private readonly ILogger<SmtpEmailService> _logger;

    public SmtpEmailService(IConfiguration configuration, ILogger<SmtpEmailService> logger)
    {
        _configuration = configuration;
        _logger = logger;
    }

    public async Task SendAsync(string to, string subject, string body, CancellationToken cancellationToken = default)
    {
        var host = _configuration["Smtp:Host"];

        if (string.IsNullOrWhiteSpace(host))
        {
            _logger.LogInformation("SMTP host ayarlanmamış. E-posta simüle ediliyor. To={To}, Subject={Subject}, Body={Body}", to, subject, body);
            return;
        }

        var port = _configuration.GetValue<int>("Smtp:Port", 587);
        var username = _configuration["Smtp:Username"] ?? string.Empty;
        var password = _configuration["Smtp:Password"] ?? string.Empty;
        var from = _configuration["Smtp:From"] ?? username;

        using var client = new SmtpClient(host, port)
        {
            EnableSsl = true,
            Credentials = new NetworkCredential(username, password)
        };

        var message = new MailMessage(from, to, subject, body)
        {
            IsBodyHtml = true
        };

        await client.SendMailAsync(message, cancellationToken);
        _logger.LogInformation("E-posta gönderildi. To={To}, Subject={Subject}", to, subject);
    }
}
