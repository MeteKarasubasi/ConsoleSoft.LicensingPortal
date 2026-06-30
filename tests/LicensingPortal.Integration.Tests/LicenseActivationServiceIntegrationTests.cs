using LicensingPortal.Application.DTOs;
using LicensingPortal.Application.Interfaces;
using LicensingPortal.Application.Services;
using LicensingPortal.Domain.Entities;
using LicensingPortal.Domain.Enums;
using LicensingPortal.Domain.Interfaces;
using LicensingPortal.Infrastructure.Data;
using LicensingPortal.Infrastructure.Licensing;
using LicensingPortal.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace LicensingPortal.Integration.Tests;

public class LicenseActivationServiceIntegrationTests : IDisposable
{
    private readonly ApplicationDbContext _context;
    private readonly ILicenseActivationService _activationService;
    private readonly ILicenseGeneratorService _generator;
    private string _privateKey = string.Empty;

    public LicenseActivationServiceIntegrationTests()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        _context = new ApplicationDbContext(options);
        _context.Database.EnsureCreated();

        SeedData();

        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["ConnectionStrings:DefaultConnection"] = "InMemory",
                ["Licensing:PrivateKeyPem"] = _privateKey
            })
            .Build();

        _generator = new LicenseGeneratorService();
        var licenseRepo = new Repository<License>(_context);
        var machineRepo = new Repository<Machine>(_context);
        var productRepo = new Repository<Product>(_context);
        var activationLogRepo = new Repository<ActivationLog>(_context);
        var unitOfWork = new UnitOfWork(_context);
        var webhookDispatcher = new NoopWebhookDispatcher();

        _activationService = new LicenseActivationService(
            licenseRepo, machineRepo, productRepo, activationLogRepo, _generator, unitOfWork, configuration, webhookDispatcher);
    }

    private void SeedData()
    {
        var generator = new LicenseGeneratorService();
        var (_, publicKey) = generator.GenerateKeyPairAsync().GetAwaiter().GetResult();
        _privateKey = generator.GenerateKeyPairAsync().GetAwaiter().GetResult().PrivateKeyPem;

        var product = _context.Products.FirstOrDefault(p => p.Code == "glassoft");
        if (product == null)
        {
            product = new Product
            {
                Name = "GlassSoft",
                Code = "glassoft",
                PublicKeyPem = publicKey
            };
            _context.Products.Add(product);
        }
        else
        {
            product.PublicKeyPem = publicKey;
        }

        var policy = _context.LicensePolicies.FirstOrDefault(p => p.Name == "Annual-1Year" && p.ProductId == product.Id);
        if (policy == null)
        {
            policy = new LicensePolicy
            {
                ProductId = product.Id,
                Name = "Annual-1Year",
                Type = LicenseType.Subscription,
                DefaultValidityDays = 365
            };
            _context.LicensePolicies.Add(policy);
        }

        _context.SaveChanges();

        var customer = new Customer
        {
            Name = "Test Cam A.Ş.",
            Email = "test@example.com"
        };

        _context.Customers.Add(customer);
        _context.SaveChanges();

        var installation = new Installation
        {
            ProductId = product.Id,
            CustomerId = customer.Id,
            InstallationId = Guid.NewGuid().ToString("N"),
            Name = "Ana Kurulum"
        };

        _context.Installations.Add(installation);
        _context.SaveChanges();

        var license = new License
        {
            LicenseKey = "GS-2026-001-ABCD",
            InstallationId = installation.Id,
            LicensePolicyId = policy.Id,
            Status = LicenseStatus.Active,
            IssuedAtUtc = DateTime.UtcNow,
            ExpiresAtUtc = DateTime.UtcNow.AddYears(1),
            MaxUsers = 10,
            MaxMachines = 2,
            ModulesJson = "[\"Customers\",\"Sales\"]"
        };

        _context.Licenses.Add(license);
        _context.SaveChanges();
    }

    [Fact]
    public async Task ActivateAsync_FirstMachine_ReturnsSuccess()
    {
        var installation = await _context.Installations.FirstAsync();
        var request = new LicenseActivationRequest
        {
            LicenseKey = "GS-2026-001-ABCD",
            InstallationId = installation.InstallationId,
            MachineFingerprint = "fp-machine-1",
            MachineName = "PC-1"
        };

        var response = await _activationService.ActivateAsync(request);

        Assert.True(response.IsValid);
        Assert.NotNull(response.LicenseFile);
        Assert.Equal(2, response.MaxMachines);
    }

    [Fact]
    public async Task ActivateAsync_ExceedsMaxMachines_ReturnsRejected()
    {
        var installation = await _context.Installations.FirstAsync();

        await _activationService.ActivateAsync(new LicenseActivationRequest
        {
            LicenseKey = "GS-2026-001-ABCD",
            InstallationId = installation.InstallationId,
            MachineFingerprint = "fp-machine-1"
        });

        await _activationService.ActivateAsync(new LicenseActivationRequest
        {
            LicenseKey = "GS-2026-001-ABCD",
            InstallationId = installation.InstallationId,
            MachineFingerprint = "fp-machine-2"
        });

        var response = await _activationService.ActivateAsync(new LicenseActivationRequest
        {
            LicenseKey = "GS-2026-001-ABCD",
            InstallationId = installation.InstallationId,
            MachineFingerprint = "fp-machine-3"
        });

        Assert.False(response.IsValid);
        Assert.Contains("Cihaz limiti dolu", response.Message);
    }

    [Fact]
    public async Task ValidateAsync_ActiveMachine_ReturnsValid()
    {
        var installation = await _context.Installations.FirstAsync();
        await _activationService.ActivateAsync(new LicenseActivationRequest
        {
            LicenseKey = "GS-2026-001-ABCD",
            InstallationId = installation.InstallationId,
            MachineFingerprint = "fp-machine-1"
        });

        var response = await _activationService.ValidateAsync(new LicenseValidationRequest
        {
            LicenseKey = "GS-2026-001-ABCD",
            MachineFingerprint = "fp-machine-1"
        });

        Assert.True(response.IsValid);
    }

    public void Dispose()
    {
        _context.Dispose();
    }

    private sealed class NoopWebhookDispatcher : IWebhookDispatcher
    {
        public Task DispatchAsync(string eventName, object payload, CancellationToken cancellationToken = default)
            => Task.CompletedTask;
    }
}
