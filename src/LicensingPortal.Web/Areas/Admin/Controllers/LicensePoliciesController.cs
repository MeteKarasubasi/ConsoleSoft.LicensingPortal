using LicensingPortal.Application.Interfaces;
using LicensingPortal.Domain.Entities;
using LicensingPortal.Domain.Enums;
using LicensingPortal.Infrastructure.Data;
using LicensingPortal.Web.Security;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace LicensingPortal.Web.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Policy = AdminPolicyNames.ProductManage)]
[EnableRateLimiting("Admin")]
public class LicensePoliciesController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly IAuditService _auditService;

    public LicensePoliciesController(ApplicationDbContext context, IAuditService auditService)
    {
        _context = context;
        _auditService = auditService;
    }

    public async Task<IActionResult> Index(int? productId)
    {
        var products = await _context.Products
            .AsNoTracking()
            .OrderBy(p => p.Name)
            .ToListAsync();

        var policies = await _context.LicensePolicies
            .AsNoTracking()
            .Include(p => p.Product)
            .Where(p => !productId.HasValue || p.ProductId == productId.Value)
            .OrderBy(p => p.Product.Name)
            .ThenBy(p => p.Name)
            .ToListAsync();

        ViewBag.Products = products;
        ViewBag.SelectedProductId = productId;

        return View(policies);
    }

    public async Task<IActionResult> Details(int id)
    {
        var policy = await _context.LicensePolicies
            .AsNoTracking()
            .Include(p => p.Product)
            .FirstOrDefaultAsync(p => p.Id == id);

        if (policy == null)
        {
            return NotFound();
        }

        var featureIds = JsonSerializer.Deserialize<List<int>>(policy.AllowedFeaturesJson) ?? new List<int>();
        var features = await _context.Features
            .AsNoTracking()
            .Where(f => featureIds.Contains(f.Id))
            .ToListAsync();

        ViewBag.Features = features;
        return View(policy);
    }

    public async Task<IActionResult> Create(int? productId)
    {
        await PopulateProductsAsync(productId);
        await PopulateFeaturesAsync(productId);
        ViewBag.Types = GetLicenseTypes();
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(LicensePolicy policy, int[] selectedFeatures)
    {
        if (!ModelState.IsValid)
        {
            await PopulateProductsAsync(policy.ProductId);
            await PopulateFeaturesAsync(policy.ProductId);
            ViewBag.Types = GetLicenseTypes(policy.Type);
            return View(policy);
        }

        policy.AllowedFeaturesJson = JsonSerializer.Serialize(selectedFeatures ?? Array.Empty<int>());
        policy.CreatedAt = DateTime.UtcNow;
        _context.LicensePolicies.Add(policy);
        await _context.SaveChangesAsync();

        await _auditService.LogAsync(nameof(LicensePolicy), policy.Id.ToString(), "Create",
            $"{{\"name\":\"{policy.Name}\",\"productId\":{policy.ProductId}}}");

        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var policy = await _context.LicensePolicies.FindAsync(id);
        if (policy == null)
        {
            return NotFound();
        }

        await PopulateProductsAsync(policy.ProductId);
        await PopulateFeaturesAsync(policy.ProductId);
        ViewBag.Types = GetLicenseTypes(policy.Type);
        ViewBag.SelectedFeatures = JsonSerializer.Deserialize<List<int>>(policy.AllowedFeaturesJson) ?? new List<int>();
        return View(policy);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, LicensePolicy policy, int[] selectedFeatures)
    {
        if (id != policy.Id)
        {
            return BadRequest();
        }

        if (!ModelState.IsValid)
        {
            await PopulateProductsAsync(policy.ProductId);
            await PopulateFeaturesAsync(policy.ProductId);
            ViewBag.Types = GetLicenseTypes(policy.Type);
            ViewBag.SelectedFeatures = (selectedFeatures ?? Array.Empty<int>()).ToList();
            return View(policy);
        }

        var existing = await _context.LicensePolicies.FindAsync(id);
        if (existing == null)
        {
            return NotFound();
        }

        existing.ProductId = policy.ProductId;
        existing.Name = policy.Name;
        existing.Description = policy.Description;
        existing.Type = policy.Type;
        existing.DefaultValidityDays = policy.DefaultValidityDays;
        existing.DefaultMaxUsers = policy.DefaultMaxUsers;
        existing.DefaultMaxMachines = policy.DefaultMaxMachines;
        existing.AllowedFeaturesJson = JsonSerializer.Serialize(selectedFeatures ?? Array.Empty<int>());
        existing.IsActive = policy.IsActive;

        await _context.SaveChangesAsync();

        await _auditService.LogAsync(nameof(LicensePolicy), existing.Id.ToString(), "Update");

        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int id)
    {
        var policy = await _context.LicensePolicies
            .AsNoTracking()
            .Include(p => p.Product)
            .FirstOrDefaultAsync(p => p.Id == id);

        if (policy == null)
        {
            return NotFound();
        }

        return View(policy);
    }

    [HttpPost]
    [ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var policy = await _context.LicensePolicies
            .Include(p => p.Licenses)
            .FirstOrDefaultAsync(p => p.Id == id);

        if (policy == null)
        {
            return NotFound();
        }

        foreach (var license in policy.Licenses)
        {
            license.IsDeleted = true;
            license.DeletedAt = DateTime.UtcNow;
        }

        _context.LicensePolicies.Remove(policy);
        await _context.SaveChangesAsync();

        await _auditService.LogAsync(nameof(LicensePolicy), id.ToString(), "Delete");

        return RedirectToAction(nameof(Index));
    }

    private async Task PopulateProductsAsync(int? selectedId = null)
    {
        var products = await _context.Products
            .AsNoTracking()
            .Where(p => p.IsActive)
            .OrderBy(p => p.Name)
            .ToListAsync();

        ViewBag.Products = products.Select(p => new SelectListItem
        {
            Value = p.Id.ToString(),
            Text = p.Name,
            Selected = p.Id == selectedId
        }).ToList();
    }

    private async Task PopulateFeaturesAsync(int? productId, int[]? selectedIds = null)
    {
        var features = await _context.Features
            .AsNoTracking()
            .Where(f => productId == null || f.ProductId == productId.Value)
            .OrderBy(f => f.Name)
            .ToListAsync();

        ViewBag.Features = features.Select(f => new SelectListItem
        {
            Value = f.Id.ToString(),
            Text = $"{f.Code} - {f.Name}",
            Selected = selectedIds?.Contains(f.Id) ?? false
        }).ToList();
    }

    private static List<SelectListItem> GetLicenseTypes(LicenseType? selected = null)
    {
        return Enum.GetValues<LicenseType>()
            .Select(t => new SelectListItem
            {
                Value = ((int)t).ToString(),
                Text = t.ToString(),
                Selected = t == selected
            })
            .ToList();
    }
}
