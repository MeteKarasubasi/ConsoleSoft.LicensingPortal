using LicensingPortal.Infrastructure.Data;
using LicensingPortal.Infrastructure.Licensing;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace LicensingPortal.Integration.Tests;

public class CustomWebApplicationFactory : WebApplicationFactory<Program>
{
    private static readonly string _privateKey;
    private static readonly string _publicKey;

    static CustomWebApplicationFactory()
    {
        var generator = new LicenseGeneratorService();
        var (privateKey, publicKey) = generator.GenerateKeyPairAsync().GetAwaiter().GetResult();
        _privateKey = privateKey;
        _publicKey = publicKey;
    }

    public string PrivateKey => _privateKey;
    public string PublicKey => _publicKey;

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureAppConfiguration((_, config) =>
        {
            config.AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["ConnectionStrings:DefaultConnection"] = "InMemory",
                ["AdminSeed:Enabled"] = "true",
                ["AdminSeed:Email"] = "admin@consolesoft.com",
                ["AdminSeed:Password"] = "TestPass123!",
                ["Licensing:PrivateKeyPem"] = _privateKey
            });
        });

        builder.ConfigureServices(services =>
        {
            // Remove the original SQL Server DbContext registration so we can swap in the in-memory provider.
            var descriptorsToRemove = services
                .Where(d =>
                    d.ServiceType == typeof(ApplicationDbContext) ||
                    d.ServiceType == typeof(DbContextOptions<ApplicationDbContext>) ||
                    IsDbContextOptionsConfiguration(d.ServiceType, typeof(ApplicationDbContext)))
                .ToList();

            foreach (var descriptor in descriptorsToRemove)
            {
                services.Remove(descriptor);
            }

            services.AddDbContext<ApplicationDbContext>(options => options.UseInMemoryDatabase("E2E"));
        });
    }

    private static bool IsDbContextOptionsConfiguration(Type serviceType, Type contextType)
    {
        if (!serviceType.IsGenericType)
        {
            return false;
        }

        var genericType = serviceType.GetGenericTypeDefinition();
        return genericType.Name == "IDbContextOptionsConfiguration`1" &&
               serviceType.GenericTypeArguments[0] == contextType;
    }
}
