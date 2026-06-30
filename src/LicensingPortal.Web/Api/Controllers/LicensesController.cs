using System.Security.Claims;
using LicensingPortal.Application.DTOs;
using LicensingPortal.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace LicensingPortal.Web.Api.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
[AllowAnonymous]
[EnableRateLimiting("PublicApi")]
public class LicensesController : ControllerBase
{
    private readonly ILicenseActivationService _activationService;

    public LicensesController(ILicenseActivationService activationService)
    {
        _activationService = activationService;
    }

    [HttpPost("activate")]
    public async Task<IActionResult> Activate([FromBody] LicenseActivationRequest request, CancellationToken cancellationToken)
    {
        if (!HasScope("licenses:activate"))
        {
            return StatusCode(StatusCodes.Status403Forbidden);
        }

        var response = await _activationService.ActivateAsync(request, cancellationToken);
        if (!response.IsValid)
            return BadRequest(response);

        return Ok(response);
    }

    [HttpPost("validate")]
    public async Task<IActionResult> Validate([FromBody] LicenseValidationRequest request, CancellationToken cancellationToken)
    {
        if (!HasScope("licenses:validate"))
        {
            return StatusCode(StatusCodes.Status403Forbidden);
        }

        var response = await _activationService.ValidateAsync(request, cancellationToken);
        if (!response.IsValid)
            return BadRequest(response);

        return Ok(response);
    }

    private bool HasScope(string requiredScope)
    {
        var scopes = User.FindFirstValue("ApiKeyScopes");
        if (string.IsNullOrWhiteSpace(scopes))
        {
            return false;
        }

        return scopes
            .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Any(scope => string.Equals(scope, requiredScope, StringComparison.OrdinalIgnoreCase));
    }
}
