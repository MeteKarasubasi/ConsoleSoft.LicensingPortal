using System.Net;
using System.Net.Http.Json;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using LicensingPortal.Application.DTOs;
using LicensingPortal.Domain.Entities;
using LicensingPortal.Domain.Enums;
using LicensingPortal.Infrastructure.Data;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace LicensingPortal.Integration.Tests;

public class LicensingPortalE2ETests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly CustomWebApplicationFactory _factory;

    public LicensingPortalE2ETests(CustomWebApplicationFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task PublicApi_WithoutApiKey_Returns401()
    {
        var client = _factory.CreateClient();

        var response = await client.PostAsJsonAsync("/api/v1/licenses/activate", new
        {
            licenseKey = "TEST-KEY",
            installationId = "install-id",
            machineFingerprint = "fp-1"
        });

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task PublicApi_ActivationFlow_ReturnsLicenseFile()
    {
        var (plainKey, _) = await SeedApiKeyAsync();
        var licenseKey = await SeedLicenseAsync();

        var client = _factory.CreateClient();
        client.DefaultRequestHeaders.Add("Authorization", $"ApiKey {plainKey}");

        using var scope = _factory.Services.CreateScope();
        await using var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var installation = await context.Installations.FirstAsync();

        var response = await client.PostAsJsonAsync("/api/v1/licenses/activate", new LicenseActivationRequest
        {
            LicenseKey = licenseKey,
            InstallationId = installation.InstallationId,
            MachineFingerprint = "fp-1",
            MachineName = "PC-1"
        });

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var result = await response.Content.ReadFromJsonAsync<LicenseActivationResponse>();
        Assert.NotNull(result);
        Assert.True(result.IsValid);
        Assert.NotNull(result.LicenseFile);
        Assert.Contains("signature", result.LicenseFile, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task PublicApi_ValidateWithoutValidateScope_Returns403()
    {
        var (plainKey, _) = await SeedApiKeyAsync("licenses:activate");
        var client = _factory.CreateClient();
        client.DefaultRequestHeaders.Add("Authorization", $"ApiKey {plainKey}");

        var response = await client.PostAsJsonAsync("/api/v1/licenses/validate", new LicenseValidationRequest
        {
            LicenseKey = "TEST-KEY",
            MachineFingerprint = "fp-1"
        });

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task AdminDashboard_RequiresAuthentication()
    {
        var client = _factory.CreateClient(new WebApplicationFactoryClientOptions { AllowAutoRedirect = false });

        var response = await client.GetAsync("/Admin/Dashboard");

        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
        var location = response.Headers.Location?.ToString();
        Assert.NotNull(location);
        Assert.Contains("/Account/Login", location);
    }

    [Fact]
    public async Task AdminLogin_RedirectsToDashboard()
    {
        var client = _factory.CreateClient(new WebApplicationFactoryClientOptions { HandleCookies = true, AllowAutoRedirect = false });

        var loginPage = await client.GetAsync("/Account/Login?returnUrl=/Admin/Dashboard");
        var loginHtml = await loginPage.Content.ReadAsStringAsync();
        var token = ExtractAntiForgeryToken(loginHtml);
        Assert.NotNull(token);

        var content = new FormUrlEncodedContent(new[]
        {
            new KeyValuePair<string, string>("Email", "admin@consolesoft.com"),
            new KeyValuePair<string, string>("Password", "TestPass123!"),
            new KeyValuePair<string, string>("RememberMe", "false"),
            new KeyValuePair<string, string>("__RequestVerificationToken", token),
            new KeyValuePair<string, string>("returnUrl", "/Admin/Dashboard")
        });

        var response = await client.PostAsync("/Account/Login?returnUrl=/Admin/Dashboard", content);

        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
        Assert.Equal("/Admin/Dashboard", response.Headers.Location?.ToString());

        var dashboard = await client.GetAsync("/Admin/Dashboard");
        Assert.Equal(HttpStatusCode.OK, dashboard.StatusCode);
    }

    private static string ExtractAntiForgeryToken(string html)
    {
        var match = Regex.Match(html, @"name=""__RequestVerificationToken"" type=""hidden"" value=""([^""]+)""");
        return match.Success ? match.Groups[1].Value : string.Empty;
    }

    private async Task<(string PlainKey, string Prefix)> SeedApiKeyAsync(string scopes = "licenses:activate, licenses:validate")
    {
        using var scope = _factory.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

        var plainKey = $"lp_{Guid.NewGuid():N}";
        var separatorIndex = plainKey.IndexOf('_');
        var secret = plainKey.Substring(separatorIndex + 1);
        var prefix = secret[..10];

        context.ApiKeys.Add(new ApiKey
        {
            Name = "E2E Test Key",
            Scopes = scopes,
            KeyPrefix = prefix,
            KeyHash = ComputeHash(secret),
            CreatedBy = "test",
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        });

        await context.SaveChangesAsync();
        return (plainKey, prefix);
    }

    private static string ComputeHash(string input)
    {
        var hash = SHA256.HashData(Encoding.UTF8.GetBytes(input));
        return BitConverter.ToString(hash).Replace("-", string.Empty).ToLowerInvariant();
    }

    private async Task<string> SeedLicenseAsync()
    {
        using var scope = _factory.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

        var product = await context.Products.FirstOrDefaultAsync(p => p.Code == "glassoft");
        if (product == null)
        {
            product = new Product
            {
                Name = "GlassSoft",
                Code = "glassoft",
                PublicKeyPem = _factory.PublicKey,
                IsActive = true
            };
            context.Products.Add(product);
            await context.SaveChangesAsync();
        }

        var policy = await context.LicensePolicies.FirstOrDefaultAsync(p => p.Name == "Annual-1Year" && p.ProductId == product.Id);
        if (policy == null)
        {
            policy = new LicensePolicy
            {
                ProductId = product.Id,
                Name = "Annual-1Year",
                Type = LicenseType.Subscription,
                DefaultValidityDays = 365,
                DefaultMaxUsers = 10,
                DefaultMaxMachines = 2
            };
            context.LicensePolicies.Add(policy);
            await context.SaveChangesAsync();
        }

        var customer = new Customer
        {
            Name = "E2E Customer",
            Email = "e2e@example.com"
        };
        context.Customers.Add(customer);
        await context.SaveChangesAsync();

        var installation = new Installation
        {
            ProductId = product.Id,
            CustomerId = customer.Id,
            InstallationId = Guid.NewGuid().ToString("N"),
            Name = "E2E Installation"
        };
        context.Installations.Add(installation);
        await context.SaveChangesAsync();

        var license = new License
        {
            LicenseKey = "GS-2026-E2E-TEST",
            InstallationId = installation.Id,
            LicensePolicyId = policy.Id,
            Status = LicenseStatus.Active,
            IssuedAtUtc = DateTime.UtcNow,
            ExpiresAtUtc = DateTime.UtcNow.AddYears(1),
            MaxUsers = 10,
            MaxMachines = 2,
            ModulesJson = "[\"Customers\",\"Sales\"]",
            CreatedAt = DateTime.UtcNow
        };
        context.Licenses.Add(license);
        await context.SaveChangesAsync();

        return license.LicenseKey;
    }
}
