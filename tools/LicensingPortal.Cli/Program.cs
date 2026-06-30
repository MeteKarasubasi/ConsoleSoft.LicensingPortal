using System.CommandLine;
using System.CommandLine.NamingConventionBinder;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using LicensingPortal.Application;
using LicensingPortal.Domain.Entities;
using LicensingPortal.Domain.Enums;
using LicensingPortal.Domain.Interfaces;
using LicensingPortal.Infrastructure;
using LicensingPortal.Infrastructure.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

var host = Host.CreateDefaultBuilder(args)
    .ConfigureAppConfiguration(config => config.AddEnvironmentVariables(prefix: "LP_"))
    .ConfigureServices((context, services) =>
    {
        services.AddInfrastructure(context.Configuration);
        services.AddApplication();
    })
    .Build();

var root = new RootCommand("ConsoleSoft Licensing Portal CLI");

// generate-key-pair
var generateKeyPairCommand = new Command("generate-key-pair", "Generate an RSA key pair for license signing");
generateKeyPairCommand.SetHandler(async () =>
{
    using var scope = host.Services.CreateScope();
    var generator = scope.ServiceProvider.GetRequiredService<ILicenseGeneratorService>();

    var (privateKeyPem, publicKeyPem) = await generator.GenerateKeyPairAsync();

    Console.WriteLine("Private key PEM (store as a secret; never commit):");
    Console.WriteLine(privateKeyPem);
    Console.WriteLine();
    Console.WriteLine("Public key PEM (store with the product and distribute to clients for offline validation):");
    Console.WriteLine(publicKeyPem);
});

root.AddCommand(generateKeyPairCommand);

// generate-licenses
var productIdOption = new Option<int>("--product-id", "Product ID") { IsRequired = true };
var customerIdOption = new Option<int>("--customer-id", "Customer ID") { IsRequired = true };
var installationIdOption = new Option<int>("--installation-id", "Installation ID") { IsRequired = true };
var policyIdOption = new Option<int>("--policy-id", "License policy ID") { IsRequired = true };
var countOption = new Option<int>("--count", () => 1, "Number of licenses to generate");
var maxUsersOption = new Option<int?>("--max-users", () => null, "Max users override");
var maxMachinesOption = new Option<int?>("--max-machines", () => null, "Max machines override");
var modulesOption = new Option<string?>("--modules", () => null, "Comma-separated module codes");

var generateLicensesCommand = new Command("generate-licenses", "Generate license keys");
generateLicensesCommand.AddOption(productIdOption);
generateLicensesCommand.AddOption(customerIdOption);
generateLicensesCommand.AddOption(installationIdOption);
generateLicensesCommand.AddOption(policyIdOption);
generateLicensesCommand.AddOption(countOption);
generateLicensesCommand.AddOption(maxUsersOption);
generateLicensesCommand.AddOption(maxMachinesOption);
generateLicensesCommand.AddOption(modulesOption);

generateLicensesCommand.SetHandler(async (int productId, int customerId, int installationId, int policyId, int count, int? maxUsers, int? maxMachines, string? modules) =>
{
    using var scope = host.Services.CreateScope();
    var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    var generator = scope.ServiceProvider.GetRequiredService<ILicenseGeneratorService>();

    var product = await context.Products.FindAsync(productId);
    if (product == null)
    {
        Console.WriteLine($"Product {productId} not found.");
        return;
    }

    var customer = await context.Customers.FindAsync(customerId);
    if (customer == null)
    {
        Console.WriteLine($"Customer {customerId} not found.");
        return;
    }

    var installation = await context.Installations.FindAsync(installationId);
    if (installation == null)
    {
        Console.WriteLine($"Installation {installationId} not found.");
        return;
    }

    var policy = await context.LicensePolicies.FindAsync(policyId);
    if (policy == null)
    {
        Console.WriteLine($"License policy {policyId} not found.");
        return;
    }

    var moduleList = modules?
        .Split(',', StringSplitOptions.RemoveEmptyEntries)
        .Select(m => m.Trim())
        .Where(m => !string.IsNullOrEmpty(m))
        .ToList() ?? new List<string>();

    for (int i = 0; i < count; i++)
    {
        var licenseKey = await generator.GenerateLicenseKeyAsync(product.Code);
        var license = new License
        {
            LicenseKey = licenseKey,
            InstallationId = installationId,
            LicensePolicyId = policyId,
            Status = LicenseStatus.Active,
            IssuedAtUtc = DateTime.UtcNow,
            ExpiresAtUtc = DateTime.UtcNow.AddDays(policy.DefaultValidityDays),
            MaxUsers = maxUsers ?? policy.DefaultMaxUsers ?? 1,
            MaxMachines = maxMachines ?? policy.DefaultMaxMachines ?? 1,
            ModulesJson = JsonSerializer.Serialize(moduleList),
            CreatedAt = DateTime.UtcNow
        };

        context.Licenses.Add(license);
        await context.SaveChangesAsync();

        Console.WriteLine($"Generated license: {licenseKey}");
    }

    Console.WriteLine($"{count} license(s) created.");
}, productIdOption, customerIdOption, installationIdOption, policyIdOption, countOption, maxUsersOption, maxMachinesOption, modulesOption);

root.AddCommand(generateLicensesCommand);

// generate-api-key
var apiKeyNameOption = new Option<string>("--name", "API key name") { IsRequired = true };
var apiKeyScopesOption = new Option<string?>(
    "--scopes",
    () => "licenses:activate, licenses:validate",
    "Comma-separated scopes. Allowed: licenses:activate, licenses:validate, licenses:read, licenses:write");

var generateApiKeyCommand = new Command("generate-api-key", "Generate and store an API key");
generateApiKeyCommand.AddOption(apiKeyNameOption);
generateApiKeyCommand.AddOption(apiKeyScopesOption);

generateApiKeyCommand.SetHandler(async (string name, string? scopes) =>
{
    using var scope = host.Services.CreateScope();
    var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    var normalizedScopes = NormalizeApiKeyScopes(scopes);
    if (normalizedScopes.Count == 0)
    {
        Console.Error.WriteLine("No valid scopes supplied.");
        return;
    }

    var plainKey = GenerateApiKey();
    var separatorIndex = plainKey.IndexOf('_');
    var secret = plainKey.Substring(separatorIndex + 1);
    var prefix = GetKeyPrefix(secret);

    var apiKey = new ApiKey
    {
        Name = name,
        Scopes = string.Join(", ", normalizedScopes),
        KeyPrefix = prefix,
        KeyHash = ComputeHash(secret),
        CreatedBy = "cli",
        IsActive = true,
        CreatedAt = DateTime.UtcNow
    };

    context.ApiKeys.Add(apiKey);
    await context.SaveChangesAsync();

    Console.WriteLine($"API key created: {plainKey}");
}, apiKeyNameOption, apiKeyScopesOption);

root.AddCommand(generateApiKeyCommand);

// create-admin
var adminEmailOption = new Option<string>("--email", "Admin e-mail") { IsRequired = true };
var adminPasswordOption = new Option<string>("--password", "Admin password") { IsRequired = true };

var createAdminCommand = new Command("create-admin", "Create an admin PortalUser");
createAdminCommand.AddOption(adminEmailOption);
createAdminCommand.AddOption(adminPasswordOption);

createAdminCommand.SetHandler(async (string email, string password) =>
{
    using var scope = host.Services.CreateScope();
    var userManager = scope.ServiceProvider.GetRequiredService<UserManager<PortalUser>>();
    var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();

    const string adminRoleName = "Admin";
    if (!await roleManager.RoleExistsAsync(adminRoleName))
    {
        await roleManager.CreateAsync(new IdentityRole(adminRoleName));
    }

    var existingUser = await userManager.FindByEmailAsync(email);
    if (existingUser != null)
    {
        Console.WriteLine($"User {email} already exists.");
        return;
    }

    var user = new PortalUser
    {
        UserName = email,
        Email = email,
        EmailConfirmed = true,
        FirstName = "Admin",
        LastName = "User",
        Role = PortalUserRole.Admin,
        IsActive = true
    };

    var result = await userManager.CreateAsync(user, password);
    if (!result.Succeeded)
    {
        foreach (var error in result.Errors)
        {
            Console.WriteLine($"Error: {error.Description}");
        }

        return;
    }

    await userManager.AddToRoleAsync(user, adminRoleName);
    Console.WriteLine($"Admin user {email} created.");
}, adminEmailOption, adminPasswordOption);

root.AddCommand(createAdminCommand);

return await root.InvokeAsync(args);

static string GenerateApiKey()
{
    const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789";
    var sb = new StringBuilder("lp_");
    var buffer = new byte[32];

    using var rng = RandomNumberGenerator.Create();
    rng.GetBytes(buffer);

    for (int i = 0; i < 32; i++)
    {
        sb.Append(chars[buffer[i] % chars.Length]);
    }

    return sb.ToString();
}

static string ComputeHash(string input)
{
    var hash = SHA256.HashData(Encoding.UTF8.GetBytes(input));
    return BitConverter.ToString(hash).Replace("-", string.Empty).ToLowerInvariant();
}

static string GetKeyPrefix(string secret)
{
    const int prefixLength = 10;
    return secret.Length <= prefixLength ? secret : secret[..prefixLength];
}

static List<string> NormalizeApiKeyScopes(string? scopes)
{
    var allowedScopes = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
    {
        "licenses:activate",
        "licenses:validate",
        "licenses:read",
        "licenses:write"
    };

    return (scopes ?? string.Empty)
        .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
        .Where(allowedScopes.Contains)
        .Distinct(StringComparer.OrdinalIgnoreCase)
        .OrderBy(s => s, StringComparer.OrdinalIgnoreCase)
        .ToList();
}
