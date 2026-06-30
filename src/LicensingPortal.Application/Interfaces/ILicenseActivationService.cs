using LicensingPortal.Application.DTOs;

namespace LicensingPortal.Application.Interfaces;

public interface ILicenseActivationService
{
    Task<LicenseActivationResponse> ActivateAsync(LicenseActivationRequest request, CancellationToken cancellationToken = default);
    Task<LicenseValidationResponse> ValidateAsync(LicenseValidationRequest request, CancellationToken cancellationToken = default);
}
