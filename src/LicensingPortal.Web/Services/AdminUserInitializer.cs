using LicensingPortal.Domain.Entities;
using LicensingPortal.Domain.Enums;
using LicensingPortal.Web.Security;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace LicensingPortal.Web.Services;

public sealed class AdminUserInitializer : IHostedService
{
    private readonly IServiceProvider _serviceProvider;
    private readonly ILogger<AdminUserInitializer> _logger;
    private readonly IConfiguration _configuration;

    public AdminUserInitializer(
        IServiceProvider serviceProvider,
        ILogger<AdminUserInitializer> logger,
        IConfiguration configuration)
    {
        _serviceProvider = serviceProvider;
        _logger = logger;
        _configuration = configuration;
    }

    public async Task StartAsync(CancellationToken cancellationToken)
    {
        try
        {
            await SeedAdminAsync(cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Admin seed failed. The application will continue to start; fix database connectivity and restart to retry seeding.");
        }
    }

    private async Task SeedAdminAsync(CancellationToken cancellationToken)
    {
        using var scope = _serviceProvider.CreateScope();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<PortalUser>>();
        var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();

        foreach (var roleName in AdminPolicyNames.StandardRoles)
        {
            if (await roleManager.RoleExistsAsync(roleName))
            {
                continue;
            }

            var roleResult = await roleManager.CreateAsync(new IdentityRole(roleName));
            if (!roleResult.Succeeded)
            {
                _logger.LogError("Failed to create standard role {Role}: {Errors}", roleName, string.Join(", ", roleResult.Errors.Select(e => e.Description)));
                return;
            }
        }

        if (!_configuration.GetValue("AdminSeed:Enabled", false))
        {
            _logger.LogInformation("Admin user seed is disabled. Standard roles are synchronized.");
            return;
        }

        var adminEmail = _configuration["AdminSeed:Email"];
        var adminPassword = _configuration["AdminSeed:Password"];

        if (string.IsNullOrWhiteSpace(adminEmail) || string.IsNullOrWhiteSpace(adminPassword))
        {
            _logger.LogWarning(
                "Admin seed skipped. Configure AdminSeed:Email and AdminSeed:Password via user-secrets or server secret settings.");
            return;
        }

        var adminRole = _configuration["AdminSeed:Role"] ?? AdminPolicyNames.Admin;
        if (!string.Equals(adminRole, AdminPolicyNames.Admin, StringComparison.OrdinalIgnoreCase) &&
            !await roleManager.RoleExistsAsync(adminRole))
        {
            var roleResult = await roleManager.CreateAsync(new IdentityRole(adminRole));
            if (!roleResult.Succeeded)
            {
                _logger.LogError("Failed to create configured admin role: {Errors}", string.Join(", ", roleResult.Errors.Select(e => e.Description)));
                return;
            }
        }

        var user = await userManager.FindByEmailAsync(adminEmail);
        if (user == null)
        {
            user = new PortalUser
            {
                UserName = adminEmail,
                Email = adminEmail,
                EmailConfirmed = true,
                FirstName = _configuration["AdminSeed:FirstName"] ?? "Admin",
                LastName = _configuration["AdminSeed:LastName"] ?? "User",
                Role = PortalUserRole.Admin,
                IsActive = true
            };

            var createResult = await userManager.CreateAsync(user, adminPassword);
            if (!createResult.Succeeded)
            {
                _logger.LogError("Failed to create admin user: {Errors}", string.Join(", ", createResult.Errors.Select(e => e.Description)));
                return;
            }

            await userManager.AddToRoleAsync(user, AdminPolicyNames.Admin);
            if (!string.Equals(adminRole, AdminPolicyNames.Admin, StringComparison.OrdinalIgnoreCase))
            {
                await userManager.AddToRoleAsync(user, adminRole);
            }

            _logger.LogInformation("Admin user {AdminEmail} created successfully.", adminEmail);
        }
        else
        {
            user.EmailConfirmed = true;
            user.IsActive = true;
            user.Role = PortalUserRole.Admin;

            var updateResult = await userManager.UpdateAsync(user);
            if (!updateResult.Succeeded)
            {
                _logger.LogError("Failed to update admin user: {Errors}", string.Join(", ", updateResult.Errors.Select(e => e.Description)));
                return;
            }

            if (!await userManager.CheckPasswordAsync(user, adminPassword))
            {
                var resetToken = await userManager.GeneratePasswordResetTokenAsync(user);
                var passwordResult = await userManager.ResetPasswordAsync(user, resetToken, adminPassword);
                if (!passwordResult.Succeeded)
                {
                    _logger.LogError("Failed to synchronize admin password: {Errors}", string.Join(", ", passwordResult.Errors.Select(e => e.Description)));
                    return;
                }
            }

            if (!await userManager.IsInRoleAsync(user, AdminPolicyNames.Admin))
            {
                await userManager.AddToRoleAsync(user, AdminPolicyNames.Admin);
            }

            if (!string.Equals(adminRole, AdminPolicyNames.Admin, StringComparison.OrdinalIgnoreCase) &&
                !await userManager.IsInRoleAsync(user, adminRole))
            {
                await userManager.AddToRoleAsync(user, adminRole);
            }

            _logger.LogInformation("Admin user {AdminEmail} synchronized successfully.", adminEmail);
        }
    }

    public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;
}
