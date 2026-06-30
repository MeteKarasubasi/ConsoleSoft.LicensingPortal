using LicensingPortal.Application;
using LicensingPortal.Domain.Entities;
using LicensingPortal.Infrastructure;
using LicensingPortal.Web.Areas.Portal;
using LicensingPortal.Web.Security;
using LicensingPortal.Web.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.RateLimiting;
using System.Threading.RateLimiting;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorPages();
builder.Services.AddControllersWithViews();

builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddApplication();

builder.Services.AddScoped<IPasswordHasher<CustomerUser>, PasswordHasher<CustomerUser>>();

builder.Services.AddAuthentication()
    .AddCookie(PortalAuthDefaults.AuthenticationScheme, options =>
    {
        options.LoginPath = "/Portal/Account/Login";
        options.AccessDeniedPath = "/Portal/Account/AccessDenied";
        options.Cookie.Name = "LicensingPortal.Portal";
    });

builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Account/Login";
    options.AccessDeniedPath = "/Account/AccessDenied";
    options.Cookie.Name = "LicensingPortal.Admin";
});

builder.Services.AddAuthorization(options =>
{
    options.AddPolicy(AdminPolicyNames.AdminAccess, policy =>
        policy.RequireRole(
            AdminPolicyNames.Admin,
            AdminPolicyNames.Operator,
            AdminPolicyNames.Support,
            AdminPolicyNames.Auditor));

    options.AddPolicy(AdminPolicyNames.LicenseOperations, policy =>
        policy.RequireRole(
            AdminPolicyNames.Admin,
            AdminPolicyNames.Operator,
            AdminPolicyNames.Support));

    options.AddPolicy(AdminPolicyNames.ProductManage, policy =>
        policy.RequireRole(AdminPolicyNames.Admin, AdminPolicyNames.Operator));

    options.AddPolicy(AdminPolicyNames.SecurityManage, policy =>
        policy.RequireRole(AdminPolicyNames.Admin));

    options.AddPolicy(AdminPolicyNames.ReportsRead, policy =>
        policy.RequireRole(
            AdminPolicyNames.Admin,
            AdminPolicyNames.Operator,
            AdminPolicyNames.Support,
            AdminPolicyNames.Auditor));

    options.AddPolicy(AdminPolicyNames.AuditRead, policy =>
        policy.RequireRole(AdminPolicyNames.Admin, AdminPolicyNames.Auditor));
});

builder.Services.AddRateLimiter(options =>
{
    options.OnRejected = async (context, cancellationToken) =>
    {
        context.HttpContext.Response.StatusCode = StatusCodes.Status429TooManyRequests;
        context.HttpContext.Response.Headers.Append("Retry-After", "60");
        await context.HttpContext.Response.WriteAsync("Rate limit exceeded. Please try again later.", cancellationToken);
    };

    options.AddPolicy("PublicApi", httpContext =>
    {
        var ip = httpContext.Connection.RemoteIpAddress?.ToString()
            ?? httpContext.Request.Headers["X-Forwarded-For"].FirstOrDefault()
            ?? "unknown";
        return RateLimitPartition.GetFixedWindowLimiter(
            ip,
            _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = 20,
                Window = TimeSpan.FromMinutes(1),
                QueueProcessingOrder = QueueProcessingOrder.OldestFirst,
                QueueLimit = 0
            });
    });

    options.AddPolicy("Admin", httpContext =>
    {
        var userName = httpContext.User.Identity?.Name ?? "anonymous";
        return RateLimitPartition.GetTokenBucketLimiter(
            userName,
            _ => new TokenBucketRateLimiterOptions
            {
                TokenLimit = 200,
                ReplenishmentPeriod = TimeSpan.FromMinutes(1),
                TokensPerPeriod = 200,
                QueueProcessingOrder = QueueProcessingOrder.OldestFirst,
                QueueLimit = 0,
                AutoReplenishment = true
            });
    });
});

builder.Services.AddHostedService<AdminUserInitializer>();
builder.Services.AddHostedService<LicenseExpirationNotificationService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
}

app.UseRouting();
app.UseRateLimiter();

app.UseMiddleware<ApiKeyAuthenticationMiddleware>();
app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();
app.MapAreaControllerRoute(
    name: "portal-root",
    areaName: "Portal",
    pattern: "Portal",
    defaults: new { controller = "Licenses", action = "Index" });
app.MapAreaControllerRoute(
    name: "portal",
    areaName: "Portal",
    pattern: "Portal/{controller=Licenses}/{action=Index}/{id?}");
app.MapAreaControllerRoute(
    name: "admin",
    areaName: "Admin",
    pattern: "Admin/{controller=Dashboard}/{action=Index}/{id?}");
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Account}/{action=Login}/{id?}");
app.MapRazorPages().WithStaticAssets();

app.Run();

public partial class Program { }
