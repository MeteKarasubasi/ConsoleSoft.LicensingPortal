using LicensingPortal.Application.DTOs;
using LicensingPortal.Application.Interfaces;
using LicensingPortal.Domain.Entities;
using LicensingPortal.Domain.Enums;
using LicensingPortal.Domain.Interfaces;
using Microsoft.Extensions.Configuration;

namespace LicensingPortal.Application.Services;

public sealed class LicenseActivationService : ILicenseActivationService
{
    private readonly IRepository<License> _licenseRepository;
    private readonly IRepository<Machine> _machineRepository;
    private readonly IRepository<Product> _productRepository;
    private readonly IRepository<ActivationLog> _activationLogRepository;
    private readonly ILicenseGeneratorService _licenseGenerator;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IConfiguration _configuration;
    private readonly IWebhookDispatcher _webhookDispatcher;

    public LicenseActivationService(
        IRepository<License> licenseRepository,
        IRepository<Machine> machineRepository,
        IRepository<Product> productRepository,
        IRepository<ActivationLog> activationLogRepository,
        ILicenseGeneratorService licenseGenerator,
        IUnitOfWork unitOfWork,
        IConfiguration configuration,
        IWebhookDispatcher webhookDispatcher)
    {
        _licenseRepository = licenseRepository;
        _machineRepository = machineRepository;
        _productRepository = productRepository;
        _activationLogRepository = activationLogRepository;
        _licenseGenerator = licenseGenerator;
        _unitOfWork = unitOfWork;
        _configuration = configuration;
        _webhookDispatcher = webhookDispatcher;
    }

    public async Task<LicenseActivationResponse> ActivateAsync(LicenseActivationRequest request, CancellationToken cancellationToken = default)
    {
        var license = await _licenseRepository.SingleOrDefaultAsync(
            l => l.LicenseKey == request.LicenseKey && !l.IsDeleted,
            new[] { "Installation", "Installation.Customer" },
            cancellationToken);

        if (license == null)
            return Rejected("Lisans key geçersiz.");

        if (license.Installation == null)
            return Rejected("Lisans kurulum bilgisi eksik.");

        if (license.Status != LicenseStatus.Active)
            return Rejected($"Lisans durumu geçersiz: {license.Status}.");

        if (license.ExpiresAtUtc <= DateTime.UtcNow)
            return Rejected("Lisans süresi dolmuş.");

        if (!string.Equals(license.Installation.InstallationId, request.InstallationId, StringComparison.OrdinalIgnoreCase))
            return Rejected("Lisans bu kurulum için üretilmemiş.");

        var activeMachines = await _machineRepository.CountAsync(
            m => m.LicenseId == license.Id && m.IsActive && !m.IsDeleted,
            cancellationToken);

        var existingMachine = await _machineRepository.SingleOrDefaultAsync(
            m => m.LicenseId == license.Id && m.Fingerprint == request.MachineFingerprint,
            cancellationToken);

        if (existingMachine == null && activeMachines >= license.MaxMachines)
            return Rejected($"Cihaz limiti dolu ({activeMachines}/{license.MaxMachines}). Mevcut cihazlardan birini deaktive edin.");

        var product = await _productRepository.SingleOrDefaultAsync(p => p.Id == license.Installation.ProductId, cancellationToken);
        if (product == null)
            return Rejected("Ürün bulunamadı.");

        var privateKeyPem = _configuration["Licensing:PrivateKeyPem"];
        if (string.IsNullOrWhiteSpace(privateKeyPem))
            return Rejected("Lisans sunucusu yapılandırma hatası.");

        // Cihaz kaydet veya güncelle
        if (existingMachine != null)
        {
            existingMachine.IsActive = true;
            existingMachine.LastSeenAt = DateTime.UtcNow;
            existingMachine.Name = request.MachineName ?? existingMachine.Name;
            existingMachine.OsInfo = request.OsInfo ?? existingMachine.OsInfo;
            _machineRepository.Update(existingMachine);
        }
        else
        {
            await _machineRepository.AddAsync(new Machine
            {
                LicenseId = license.Id,
                Fingerprint = request.MachineFingerprint,
                Name = request.MachineName ?? "Unknown",
                OsInfo = request.OsInfo ?? string.Empty,
                ActivatedAt = DateTime.UtcNow,
                LastSeenAt = DateTime.UtcNow,
                IsActive = true
            }, cancellationToken);
        }

        // Lisans dosyası üret
        var modules = System.Text.Json.JsonSerializer.Deserialize<List<string>>(license.ModulesJson) ?? new List<string>();
        var payload = new LicenseFilePayload
        {
            LicenseId = license.LicenseKey,
            ProductId = product.Code,
            CustomerName = license.Installation.Customer.Name,
            InstallationId = license.Installation.InstallationId,
            MachineFingerprint = request.MachineFingerprint,
            IssuedAtUtc = DateTime.UtcNow,
            ExpiresAtUtc = license.ExpiresAtUtc,
            MaxUsers = license.MaxUsers,
            MaxMachines = license.MaxMachines,
            Modules = modules
        };

        var licenseFile = await _licenseGenerator.GenerateLicenseFileAsync(payload, privateKeyPem, cancellationToken);
        license.LicenseFileJson = licenseFile;

        _licenseRepository.Update(license);

        await _activationLogRepository.AddAsync(new ActivationLog
        {
            LicenseId = license.Id,
            MachineFingerprint = request.MachineFingerprint,
            Action = "Activate",
            Success = true,
            Message = "Aktivasyon başarılı.",
            Timestamp = DateTime.UtcNow
        }, cancellationToken);

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        await _webhookDispatcher.DispatchAsync("license.activated", new
        {
            LicenseKey = license.LicenseKey,
            ProductCode = product.Code,
            InstallationId = license.Installation.InstallationId,
            MachineFingerprint = request.MachineFingerprint,
            MachineName = request.MachineName,
            ActivatedAt = DateTime.UtcNow,
            ExpiresAtUtc = license.ExpiresAtUtc
        }, cancellationToken);

        return new LicenseActivationResponse
        {
            IsValid = true,
            Status = license.Status.ToString(),
            LicenseFile = licenseFile,
            Message = "Aktivasyon başarılı.",
            ExpiresAtUtc = license.ExpiresAtUtc,
            MaxUsers = license.MaxUsers,
            MaxMachines = license.MaxMachines,
            Modules = modules
        };
    }

    public async Task<LicenseValidationResponse> ValidateAsync(LicenseValidationRequest request, CancellationToken cancellationToken = default)
    {
        var license = await _licenseRepository.SingleOrDefaultAsync(
            l => l.LicenseKey == request.LicenseKey && !l.IsDeleted,
            cancellationToken);

        if (license == null)
            return Invalid("Lisans key geçersiz.");

        if (license.Status != LicenseStatus.Active)
            return Invalid($"Lisans durumu geçersiz: {license.Status}.");

        if (license.ExpiresAtUtc <= DateTime.UtcNow)
            return Invalid("Lisans süresi dolmuş.");

        var machine = await _machineRepository.SingleOrDefaultAsync(
            m => m.LicenseId == license.Id && m.Fingerprint == request.MachineFingerprint && m.IsActive && !m.IsDeleted,
            cancellationToken);

        if (machine == null)
            return Invalid("Bu cihaz lisans altında kayıtlı değil.");

        var modules = System.Text.Json.JsonSerializer.Deserialize<List<string>>(license.ModulesJson) ?? new List<string>();

        return new LicenseValidationResponse
        {
            IsValid = true,
            Status = license.Status.ToString(),
            Message = "Lisans geçerli.",
            ExpiresAtUtc = license.ExpiresAtUtc,
            MaxUsers = license.MaxUsers,
            MaxMachines = license.MaxMachines,
            Modules = modules
        };
    }

    private static LicenseActivationResponse Rejected(string message) => new()
    {
        IsValid = false,
        Status = "Rejected",
        Message = message
    };

    private static LicenseValidationResponse Invalid(string message) => new()
    {
        IsValid = false,
        Status = "Invalid",
        Message = message
    };
}
