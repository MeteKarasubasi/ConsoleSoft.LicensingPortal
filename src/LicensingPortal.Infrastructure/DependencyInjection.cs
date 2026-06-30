using System.Net.Sockets;
using LicensingPortal.Application.Interfaces;
using LicensingPortal.Domain.Entities;
using LicensingPortal.Domain.Interfaces;
using LicensingPortal.Infrastructure.Data;
using LicensingPortal.Infrastructure.Email;
using LicensingPortal.Infrastructure.Licensing;
using LicensingPortal.Infrastructure.Repositories;
using LicensingPortal.Infrastructure.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace LicensingPortal.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddDbContext<ApplicationDbContext>(options =>
            options.UseSqlServer(
                configuration.GetConnectionString("DefaultConnection"),
                sql =>
                {
                    sql.MigrationsAssembly(typeof(ApplicationDbContext).Assembly.FullName);
                    sql.ExecutionStrategy(context =>
                        new SqlServerTransientRetryStrategy(
                            context,
                            maxRetryCount: 6,
                            maxRetryDelay: TimeSpan.FromSeconds(12),
                            errorNumbersToAdd: SqlServerTransientRetryStrategy.TransientErrorNumbers));
                    sql.CommandTimeout(60);
                }));

        services.AddIdentity<PortalUser, Microsoft.AspNetCore.Identity.IdentityRole>(options =>
            {
                options.Password.RequireDigit = true;
                options.Password.RequireLowercase = true;
                options.Password.RequireUppercase = false;
                options.Password.RequireNonAlphanumeric = false;
                options.Password.RequiredLength = 6;
                options.User.RequireUniqueEmail = true;
            })
            .AddEntityFrameworkStores<ApplicationDbContext>()
            .AddDefaultTokenProviders();

        services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
        services.AddScoped<IUnitOfWork, UnitOfWork>();

        services.AddScoped<ILicenseGeneratorService, LicenseGeneratorService>();
        services.AddScoped<ILicenseValidatorService, LicenseValidatorService>();
        services.AddScoped<IMachineFingerprintService, MachineFingerprintService>();

        services.AddScoped<IEmailService, SmtpEmailService>();
        services.AddScoped<IAuditService, AuditService>();
        services.AddScoped<IWebhookDispatcher, WebhookDispatcher>();
        services.AddHttpContextAccessor();
        services.AddHttpClient();

        return services;
    }
}

internal sealed class SqlServerTransientRetryStrategy : SqlServerRetryingExecutionStrategy
{
    public static readonly int[] TransientErrorNumbers =
    {
        -2, 40197, 40501, 40613, 49918, 49919, 49920,
    };

    public SqlServerTransientRetryStrategy(
        ExecutionStrategyDependencies dependencies,
        int maxRetryCount,
        TimeSpan maxRetryDelay,
        IEnumerable<int> errorNumbersToAdd)
        : base(dependencies, maxRetryCount, maxRetryDelay, errorNumbersToAdd)
    {
    }

    protected override bool ShouldRetryOn(Exception? exception)
    {
        if (exception is null)
            return false;

        if (base.ShouldRetryOn(exception))
            return true;

        if (exception is SqlException sqlException)
        {
            foreach (SqlError err in sqlException.Errors)
            {
                if (TransientErrorNumbers.Contains(err.Number))
                    return true;
            }
        }

        for (Exception? inner = exception; inner is not null; inner = inner.InnerException)
        {
            switch (inner)
            {
                case SocketException socketEx:
                    if (socketEx.SocketErrorCode is SocketError.ConnectionReset
                                          or SocketError.ConnectionAborted
                                          or SocketError.TimedOut
                                          or SocketError.Shutdown
                                          or SocketError.HostUnreachable
                                          or SocketError.NetworkUnreachable
                                          or SocketError.Interrupted)
                        return true;
                    break;

                case IOException:
                    return true;

                case TimeoutException:
                    return true;
            }
        }

        return false;
    }
}
