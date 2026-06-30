using System.Security.Cryptography;
using System.Security.Claims;
using System.Text;
using LicensingPortal.Domain.Entities;
using LicensingPortal.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace LicensingPortal.Web.Security;

public sealed class ApiKeyAuthenticationMiddleware
{
    private readonly RequestDelegate _next;
    private const string ApiKeyHeaderName = "Authorization";
    private const string ApiKeyScheme = "ApiKey";

    public ApiKeyAuthenticationMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context, ApplicationDbContext dbContext)
    {
        var path = context.Request.Path;
        if (!path.StartsWithSegments("/api"))
        {
            await _next(context);
            return;
        }

        if (!context.Request.Headers.TryGetValue(ApiKeyHeaderName, out var headerValue))
        {
            await WriteUnauthorizedAsync(context, "API key required.");
            return;
        }

        var header = headerValue.ToString();
        if (!header.StartsWith(ApiKeyScheme + " ", StringComparison.OrdinalIgnoreCase))
        {
            await WriteUnauthorizedAsync(context, "Invalid API key scheme.");
            return;
        }

        var apiKey = header.Substring(ApiKeyScheme.Length + 1).Trim();
        if (string.IsNullOrWhiteSpace(apiKey))
        {
            await WriteUnauthorizedAsync(context, "API key is empty.");
            return;
        }

        var separatorIndex = apiKey.IndexOf('_');
        if (separatorIndex <= 0 || separatorIndex >= apiKey.Length - 1)
        {
            await WriteUnauthorizedAsync(context, "Invalid API key format.");
            return;
        }

        var secret = apiKey.Substring(separatorIndex + 1);
        var prefix = GetKeyPrefix(secret);
        var secretHash = ComputeHash(secret);

        var keyEntity = await dbContext.ApiKeys
            .AsNoTracking()
            .FirstOrDefaultAsync(k => k.KeyPrefix == prefix && k.KeyHash == secretHash && k.IsActive);

        if (keyEntity == null)
        {
            await WriteUnauthorizedAsync(context, "Invalid API key.");
            return;
        }

        if (keyEntity.ExpiresAt.HasValue && keyEntity.ExpiresAt.Value < DateTime.UtcNow)
        {
            await WriteUnauthorizedAsync(context, "API key expired.");
            return;
        }

        var claims = new List<Claim>
        {
            new(ClaimTypes.Name, keyEntity.Name),
            new("ApiKeyId", keyEntity.Id.ToString()),
            new("ApiKeyScopes", keyEntity.Scopes)
        };

        var identity = new ClaimsIdentity(claims, "ApiKey");
        context.User = new ClaimsPrincipal(identity);

        keyEntity.LastUsedAt = DateTime.UtcNow;
        dbContext.ApiKeys.Update(keyEntity);
        await dbContext.SaveChangesAsync();

        await _next(context);
    }

    private static async Task WriteUnauthorizedAsync(HttpContext context, string message)
    {
        context.Response.StatusCode = StatusCodes.Status401Unauthorized;
        await context.Response.WriteAsync(message);
    }

    private static string ComputeHash(string input)
    {
        var hash = SHA256.HashData(Encoding.UTF8.GetBytes(input));
        return BitConverter.ToString(hash).Replace("-", string.Empty).ToLowerInvariant();
    }

    private static string GetKeyPrefix(string secret)
    {
        const int prefixLength = 10;
        return secret.Length <= prefixLength ? secret : secret[..prefixLength];
    }
}
