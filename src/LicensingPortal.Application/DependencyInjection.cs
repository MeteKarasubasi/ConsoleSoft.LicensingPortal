using LicensingPortal.Application.Interfaces;
using LicensingPortal.Application.Services;
using Microsoft.Extensions.DependencyInjection;

namespace LicensingPortal.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<ILicenseActivationService, LicenseActivationService>();
        return services;
    }
}
