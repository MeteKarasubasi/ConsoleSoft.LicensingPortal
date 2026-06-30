using System.Security.Cryptography;
using System.Text.Json;
using LicensingPortal.Application.Interfaces;
using LicensingPortal.Domain.Entities;
using LicensingPortal.Domain.Enums;
using LicensingPortal.Infrastructure.Data;
using LicensingPortal.Web.Areas.Admin.ViewModels;
using LicensingPortal.Web.Security;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;

namespace LicensingPortal.Web.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Policy = AdminPolicyNames.LicenseOperations)]
[EnableRateLimiting("Admin")]
public class LicensesController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly IAuditService _auditService;
    private readonly IWebhookDispatcher _webhookDispatcher;

    public LicensesController(ApplicationDbContext context, IAuditService auditService, IWebhookDispatcher webhookDispatcher)
    {
        _context = context;
        _auditService = auditService;
        _webhookDispatcher = webhookDispatcher;
    }

    public async Task<IActionResult> Index()
    {
        var licenses = await _context.Licenses
            .AsNoTracking()
            .Include(l => l.Installation)
            .ThenInclude(i => i.Customer)
            .Include(l => l.LicensePolicy)
            .OrderByDescending(l => l.CreatedAt)
            .ToListAsync();

        return View(licenses);
    }

    public async Task<IActionResult> Details(int id)
    {
        var license = await _context.Licenses
            .AsNoTracking()
            .Include(l => l.Installation)
            .ThenInclude(i => i.Customer)
            .Include(l => l.LicensePolicy)
            .Include(l => l.Machines)
            .FirstOrDefaultAsync(l => l.Id == id && !l.IsDeleted);

        if (license == null)
        {
            return NotFound();
        }

        return View(license);
    }

    public async Task<IActionResult> CreateStep1()
    {
        var model = new LicenseStep1ViewModel();
        await PopulateStep1DropdownsAsync(model);
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateStep1(LicenseStep1ViewModel model)
    {
        await PopulateStep1DropdownsAsync(model);

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var productExists = await _context.Products.AnyAsync(p => p.Id == model.ProductId && p.IsActive);
        var customerExists = await _context.Customers.AnyAsync(c => c.Id == model.CustomerId);
        var installationExists = await _context.Installations.AnyAsync(i => i.Id == model.InstallationId);
        var policyExists = await _context.LicensePolicies.AnyAsync(p => p.Id == model.LicensePolicyId && p.IsActive);

        if (!productExists) ModelState.AddModelError(nameof(model.ProductId), "Geçersiz ürün.");
        if (!customerExists) ModelState.AddModelError(nameof(model.CustomerId), "Geçersiz müşteri.");
        if (!installationExists) ModelState.AddModelError(nameof(model.InstallationId), "Geçersiz kurulum.");
        if (!policyExists) ModelState.AddModelError(nameof(model.LicensePolicyId), "Geçersiz lisans politikası.");

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        TempData["LicenseProductId"] = model.ProductId;
        TempData["LicenseCustomerId"] = model.CustomerId;
        TempData["LicenseInstallationId"] = model.InstallationId;
        TempData["LicensePolicyId"] = model.LicensePolicyId;

        return RedirectToAction(nameof(CreateStep2));
    }

    public async Task<IActionResult> CreateStep2()
    {
        var productId = GetTempDataInt("LicenseProductId");
        var customerId = GetTempDataInt("LicenseCustomerId");
        var installationId = GetTempDataInt("LicenseInstallationId");
        var policyId = GetTempDataInt("LicensePolicyId");

        if (productId == null || customerId == null || installationId == null || policyId == null)
        {
            return RedirectToAction(nameof(CreateStep1));
        }

        KeepTempData();

        var policy = await _context.LicensePolicies.FindAsync(policyId.Value);
        var features = await _context.Features
            .AsNoTracking()
            .Where(f => f.ProductId == productId.Value && f.IsActive)
            .ToListAsync();

        var model = new LicenseStep2ViewModel
        {
            ProductId = productId.Value,
            CustomerId = customerId.Value,
            InstallationId = installationId.Value,
            LicensePolicyId = policyId.Value,
            MaxUsers = policy?.DefaultMaxUsers ?? 1,
            MaxMachines = policy?.DefaultMaxMachines ?? 1,
            AvailableFeatures = features
        };

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateStep2(LicenseStep2ViewModel model)
    {
        var productId = GetTempDataInt("LicenseProductId");
        var customerId = GetTempDataInt("LicenseCustomerId");
        var installationId = GetTempDataInt("LicenseInstallationId");
        var policyId = GetTempDataInt("LicensePolicyId");

        if (productId == null || customerId == null || installationId == null || policyId == null)
        {
            return RedirectToAction(nameof(CreateStep1));
        }

        model.ProductId = productId.Value;
        model.CustomerId = customerId.Value;
        model.InstallationId = installationId.Value;
        model.LicensePolicyId = policyId.Value;

        var policy = await _context.LicensePolicies.FindAsync(policyId.Value);
        if (policy == null)
        {
            return RedirectToAction(nameof(CreateStep1));
        }

        model.AvailableFeatures = await _context.Features
            .AsNoTracking()
            .Where(f => f.ProductId == productId.Value && f.IsActive)
            .ToListAsync();

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var installation = await _context.Installations
            .AsNoTracking()
            .FirstOrDefaultAsync(i => i.Id == installationId.Value);

        if (installation == null)
        {
            return RedirectToAction(nameof(CreateStep1));
        }

        var licenseKey = await GenerateLicenseKeyAsync(productId.Value);
        var modules = model.SelectedModules
            .Where(m => model.AvailableFeatures.Any(f => f.Code == m))
            .ToList();

        var license = new License
        {
            LicenseKey = licenseKey,
            InstallationId = installationId.Value,
            LicensePolicyId = policyId.Value,
            Status = LicenseStatus.Active,
            IssuedAtUtc = DateTime.UtcNow,
            ExpiresAtUtc = DateTime.UtcNow.AddDays(policy.DefaultValidityDays),
            MaxUsers = model.MaxUsers,
            MaxMachines = model.MaxMachines,
            ModulesJson = System.Text.Json.JsonSerializer.Serialize(modules),
            Notes = model.Notes,
            CreatedAt = DateTime.UtcNow
        };

        _context.Licenses.Add(license);
        await _context.SaveChangesAsync();

        await _auditService.LogAsync(nameof(License), license.Id.ToString(), "Create",
            $"{{\"licenseKey\":\"{license.LicenseKey}\",\"installationId\":{license.InstallationId}}}");

        return RedirectToAction(nameof(Details), new { id = license.Id });
    }

    public async Task<IActionResult> Renew(int id)
    {
        var license = await _context.Licenses
            .AsNoTracking()
            .Include(l => l.LicensePolicy)
            .FirstOrDefaultAsync(l => l.Id == id && !l.IsDeleted);

        if (license == null)
        {
            return NotFound();
        }

        var policies = await _context.LicensePolicies
            .AsNoTracking()
            .Where(p => p.IsActive)
            .Include(p => p.Product)
            .OrderBy(p => p.Product.Name)
            .ThenBy(p => p.Name)
            .ToListAsync();

        var defaultPolicyId = license.LicensePolicyId;
        var defaultPolicy = policies.FirstOrDefault(p => p.Id == defaultPolicyId) ?? policies.FirstOrDefault();
        var defaultExpiresAt = DateTime.UtcNow.AddDays(defaultPolicy?.DefaultValidityDays ?? 365);

        ViewBag.License = license;
        ViewBag.Policies = policies.Select(p => new SelectListItem
        {
            Value = p.Id.ToString(),
            Text = $"{p.Product.Name} - {p.Name}",
            Selected = p.Id == defaultPolicyId
        }).ToList();

        var model = new LicenseRenewViewModel
        {
            LicenseId = license.Id,
            LicensePolicyId = defaultPolicyId,
            ExpiresAtUtc = defaultExpiresAt
        };

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Renew(int id, LicenseRenewViewModel model)
    {
        if (id != model.LicenseId)
        {
            return BadRequest();
        }

        var license = await _context.Licenses
            .Include(l => l.LicensePolicy)
            .FirstOrDefaultAsync(l => l.Id == id && !l.IsDeleted);

        if (license == null)
        {
            return NotFound();
        }

        var policy = await _context.LicensePolicies
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.Id == model.LicensePolicyId && p.IsActive);

        if (policy == null)
        {
            ModelState.AddModelError(nameof(model.LicensePolicyId), "Geçersiz lisans politikası.");
        }

        if (!ModelState.IsValid)
        {
            var policies = await _context.LicensePolicies
                .AsNoTracking()
                .Where(p => p.IsActive)
                .Include(p => p.Product)
                .OrderBy(p => p.Product.Name)
                .ThenBy(p => p.Name)
                .ToListAsync();

            ViewBag.License = license;
            ViewBag.Policies = policies.Select(p => new SelectListItem
            {
                Value = p.Id.ToString(),
                Text = $"{p.Product.Name} - {p.Name}",
                Selected = p.Id == model.LicensePolicyId
            }).ToList();

            return View(model);
        }

        var history = new LicenseHistory
        {
            LicenseId = license.Id,
            Action = LicenseAction.Renew,
            PerformedBy = User.Identity?.Name ?? "system",
            OldValue = $"{{\"expiresAtUtc\":\"{license.ExpiresAtUtc:O}\",\"policyId\":{license.LicensePolicyId}}}",
            NewValue = $"{{\"expiresAtUtc\":\"{model.ExpiresAtUtc:O}\",\"policyId\":{model.LicensePolicyId}}}",
            Notes = "Lisans yenilendi."
        };

        _context.LicenseHistories.Add(history);

        license.ExpiresAtUtc = model.ExpiresAtUtc;
        license.LicensePolicyId = model.LicensePolicyId;
        license.Status = LicenseStatus.Active;
        license.UpdatedAt = DateTime.UtcNow;

        _context.ActivationLogs.Add(new ActivationLog
        {
            LicenseId = license.Id,
            Action = "Renewed",
            Success = true,
            Message = "Lisans yenilendi.",
            Timestamp = DateTime.UtcNow
        });

        await _context.SaveChangesAsync();

        await _webhookDispatcher.DispatchAsync("license.renewed", new
        {
            license.LicenseKey,
            PolicyName = license.LicensePolicy.Name,
            RenewedAt = DateTime.UtcNow,
            ExpiresAtUtc = license.ExpiresAtUtc
        });

        await _auditService.LogAsync(nameof(License), license.Id.ToString(), "Renew",
            $"{{\"expiresAtUtc\":\"{model.ExpiresAtUtc:O}\",\"policyId\":{model.LicensePolicyId}}}");

        return RedirectToAction(nameof(Details), new { id = license.Id });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Revoke(int id)
    {
        var license = await _context.Licenses.FindAsync(id);
        if (license == null)
        {
            return NotFound();
        }

        license.Status = LicenseStatus.Revoked;
        license.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        await _auditService.LogAsync(nameof(License), license.Id.ToString(), "Revoke");

        return RedirectToAction(nameof(Details), new { id = license.Id });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Suspend(int id)
    {
        var license = await _context.Licenses.FindAsync(id);
        if (license == null)
        {
            return NotFound();
        }

        license.Status = LicenseStatus.Suspended;
        license.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        await _auditService.LogAsync(nameof(License), license.Id.ToString(), "Suspend");

        return RedirectToAction(nameof(Details), new { id = license.Id });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Reactivate(int id)
    {
        var license = await _context.Licenses.FindAsync(id);
        if (license == null)
        {
            return NotFound();
        }

        license.Status = LicenseStatus.Active;
        license.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        await _auditService.LogAsync(nameof(License), license.Id.ToString(), "Reactivate");

        return RedirectToAction(nameof(Details), new { id = license.Id });
    }

    private async Task PopulateStep1DropdownsAsync(LicenseStep1ViewModel model)
    {
        var products = await _context.Products
            .AsNoTracking()
            .Where(p => p.IsActive)
            .OrderBy(p => p.Name)
            .ToListAsync();

        var customers = await _context.Customers
            .AsNoTracking()
            .OrderBy(c => c.Name)
            .ToListAsync();

        var installations = await _context.Installations
            .AsNoTracking()
            .Where(i => i.IsActive)
            .Include(i => i.Customer)
            .Include(i => i.Product)
            .OrderBy(i => i.Name)
            .ToListAsync();

        var policies = await _context.LicensePolicies
            .AsNoTracking()
            .Where(p => p.IsActive)
            .Include(p => p.Product)
            .OrderBy(p => p.Product.Name)
            .ThenBy(p => p.Name)
            .ToListAsync();

        model.Products = products.Select(p => new SelectListItem
        {
            Value = p.Id.ToString(),
            Text = p.Name,
            Selected = p.Id == model.ProductId
        }).ToList();

        model.Customers = customers.Select(c => new SelectListItem
        {
            Value = c.Id.ToString(),
            Text = c.Name,
            Selected = c.Id == model.CustomerId
        }).ToList();

        model.Installations = installations.Select(i => new SelectListItem
        {
            Value = i.Id.ToString(),
            Text = $"{i.Name} ({i.Customer?.Name} / {i.Product?.Name})",
            Selected = i.Id == model.InstallationId
        }).ToList();

        model.LicensePolicies = policies.Select(p => new SelectListItem
        {
            Value = p.Id.ToString(),
            Text = $"{p.Product.Name} - {p.Name}",
            Selected = p.Id == model.LicensePolicyId
        }).ToList();
    }

    private int? GetTempDataInt(string key)
    {
        if (TempData[key] is int value)
        {
            return value;
        }

        if (TempData[key] is string s && int.TryParse(s, out var parsed))
        {
            return parsed;
        }

        return null;
    }

    private void KeepTempData()
    {
        TempData.Keep("LicenseProductId");
        TempData.Keep("LicenseCustomerId");
        TempData.Keep("LicenseInstallationId");
        TempData.Keep("LicensePolicyId");
    }

    private async Task<string> GenerateLicenseKeyAsync(int productId)
    {
        var product = await _context.Products.FindAsync(productId);
        if (product == null)
        {
            throw new InvalidOperationException("Product not found.");
        }

        var year = DateTime.UtcNow.Year;
        var count = await _context.Licenses
            .CountAsync(l => l.Installation.ProductId == productId &&
                             l.IssuedAtUtc.Year == year &&
                             !l.IsDeleted);

        var sequence = (count + 1).ToString("D3");
        var checksum = GenerateRandomChecksum();
        return $"{product.Code.ToUpperInvariant()}-{year}-{sequence}-{checksum}";
    }

    private static string GenerateRandomChecksum()
    {
        const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
        var result = new char[4];
        var buffer = new byte[4];

        using var rng = RandomNumberGenerator.Create();
        rng.GetBytes(buffer);

        for (int i = 0; i < 4; i++)
        {
            result[i] = chars[buffer[i] % chars.Length];
        }

        return new string(result);
    }
}
