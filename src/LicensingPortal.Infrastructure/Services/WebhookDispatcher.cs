using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using LicensingPortal.Application.Interfaces;
using LicensingPortal.Domain.Entities;
using LicensingPortal.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace LicensingPortal.Infrastructure.Services;

public sealed class WebhookDispatcher : IWebhookDispatcher
{
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly ApplicationDbContext _context;
    private readonly ILogger<WebhookDispatcher> _logger;
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web)
    {
        WriteIndented = false
    };

    public WebhookDispatcher(
        IHttpClientFactory httpClientFactory,
        ApplicationDbContext context,
        ILogger<WebhookDispatcher> logger)
    {
        _httpClientFactory = httpClientFactory;
        _context = context;
        _logger = logger;
    }

    public async Task DispatchAsync(string eventName, object payload, CancellationToken cancellationToken = default)
    {
        var subscriptions = await _context.WebhookSubscriptions
            .AsNoTracking()
            .Where(s => s.IsActive)
            .ToListAsync(cancellationToken);

        subscriptions = subscriptions
            .Where(s => HandlesEvent(s.Events, eventName))
            .ToList();

        if (subscriptions.Count == 0)
        {
            return;
        }

        var bodyObject = new
        {
            Event = eventName,
            Timestamp = DateTime.UtcNow,
            Payload = payload
        };

        var body = JsonSerializer.Serialize(bodyObject, JsonOptions);
        var tasks = subscriptions.Select(s => SendAsync(s, body, cancellationToken));
        await Task.WhenAll(tasks);
    }

    private async Task SendAsync(WebhookSubscription subscription, string body, CancellationToken cancellationToken)
    {
        try
        {
            var client = _httpClientFactory.CreateClient();
            var request = new HttpRequestMessage(HttpMethod.Post, subscription.Url)
            {
                Content = new StringContent(body, Encoding.UTF8, "application/json")
            };

            request.Headers.TryAddWithoutValidation("X-Webhook-Signature", ComputeSignature(body, subscription.Secret));
            request.Headers.TryAddWithoutValidation("User-Agent", "ConsoleSoft.LicensingPortal/1.0");

            var response = await client.SendAsync(request, cancellationToken);
            if (!response.IsSuccessStatusCode)
            {
                _logger.LogWarning(
                    "Webhook delivery to {Url} returned {StatusCode}",
                    subscription.Url,
                    response.StatusCode);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to deliver webhook to {Url}", subscription.Url);
        }
    }

    private static string ComputeSignature(string body, string secret)
    {
        using var hmac = new HMACSHA256(Encoding.UTF8.GetBytes(secret));
        var hash = hmac.ComputeHash(Encoding.UTF8.GetBytes(body));
        return Convert.ToHexString(hash).ToLowerInvariant();
    }

    private static bool HandlesEvent(string events, string eventName)
    {
        if (string.Equals(events, "*", StringComparison.OrdinalIgnoreCase))
        {
            return true;
        }

        return events
            .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Any(e => string.Equals(e, eventName, StringComparison.OrdinalIgnoreCase));
    }
}
