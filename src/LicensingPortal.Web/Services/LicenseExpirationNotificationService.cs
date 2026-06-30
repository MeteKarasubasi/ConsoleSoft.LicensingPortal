using LicensingPortal.Application.Interfaces;
using LicensingPortal.Domain.Entities;
using LicensingPortal.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace LicensingPortal.Web.Services;

public class LicenseExpirationNotificationService : BackgroundService
{
    private readonly IServiceProvider _serviceProvider;
    private readonly ILogger<LicenseExpirationNotificationService> _logger;

    public LicenseExpirationNotificationService(IServiceProvider serviceProvider, ILogger<LicenseExpirationNotificationService> logger)
    {
        _serviceProvider = serviceProvider;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("Lisans bildirim servisi başlatıldı.");

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                var now = DateTime.UtcNow;
                var nextRun = now.Date.AddDays(1).AddHours(1);
                var delay = nextRun - now;

                _logger.LogInformation("Sonraki lisans bildirim çalıştırması: {NextRun}", nextRun);
                await Task.Delay(delay, stoppingToken);

                await SendNotificationsAsync(stoppingToken);
            }
            catch (OperationCanceledException)
            {
                break;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Lisans bildirim servisi hatası.");
                await Task.Delay(TimeSpan.FromHours(1), stoppingToken);
            }
        }
    }

    private async Task SendNotificationsAsync(CancellationToken cancellationToken)
    {
        using var scope = _serviceProvider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var emailService = scope.ServiceProvider.GetRequiredService<IEmailService>();

        var today = DateTime.UtcNow.Date;
        var warningDays = new[] { 30, 15, 7, 1 };

        foreach (var days in warningDays)
        {
            var targetDate = today.AddDays(days);
            var licenses = await context.Licenses
                .AsNoTracking()
                .Include(l => l.Installation)
                .ThenInclude(i => i!.Customer)
                .Include(l => l.LicensePolicy)
                .Where(l => !l.IsDeleted &&
                            l.Status != LicensingPortal.Domain.Enums.LicenseStatus.Revoked &&
                            l.ExpiresAtUtc.Date == targetDate)
                .ToListAsync(cancellationToken);

            foreach (var license in licenses)
            {
                await SendTemplateEmailAsync(context, emailService, "LicenseExpiring30Days", license, cancellationToken);
            }
        }

        var expiredLicenses = await context.Licenses
            .AsNoTracking()
            .Include(l => l.Installation)
            .ThenInclude(i => i!.Customer)
            .Where(l => !l.IsDeleted &&
                        l.Status != LicensingPortal.Domain.Enums.LicenseStatus.Revoked &&
                        l.ExpiresAtUtc.Date < today)
            .ToListAsync(cancellationToken);

        foreach (var license in expiredLicenses)
        {
            await SendTemplateEmailAsync(context, emailService, "LicenseExpired", license, cancellationToken);
        }
    }

    private async Task SendTemplateEmailAsync(ApplicationDbContext context, IEmailService emailService, string templateName, License license, CancellationToken cancellationToken)
    {
        var template = await context.EmailTemplates
            .AsNoTracking()
            .FirstOrDefaultAsync(t => t.Name == templateName && t.IsActive, cancellationToken);

        if (template == null)
        {
            _logger.LogWarning("E-posta şablonu bulunamadı: {TemplateName}", templateName);
            return;
        }

        var customerEmail = license.Installation?.Customer?.Email;
        if (string.IsNullOrWhiteSpace(customerEmail))
        {
            _logger.LogWarning("Müşteri e-posta adresi bulunamadı. LicenseId={LicenseId}", license.Id);
            return;
        }

        var subject = template.Subject
            .Replace("{LicenseKey}", license.LicenseKey)
            .Replace("{CustomerName}", license.Installation?.Customer?.Name ?? "Değerli Müşteri")
            .Replace("{ExpiresAtUtc}", license.ExpiresAtUtc.ToLocalTime().ToString("g"));

        var body = template.Body
            .Replace("{LicenseKey}", license.LicenseKey)
            .Replace("{CustomerName}", license.Installation?.Customer?.Name ?? "Değerli Müşteri")
            .Replace("{ExpiresAtUtc}", license.ExpiresAtUtc.ToLocalTime().ToString("g"));

        await emailService.SendAsync(customerEmail, subject, body, cancellationToken);
        _logger.LogInformation("Bildirim e-postası gönderildi. Template={TemplateName}, To={To}, License={LicenseKey}", templateName, customerEmail, license.LicenseKey);
    }
}
