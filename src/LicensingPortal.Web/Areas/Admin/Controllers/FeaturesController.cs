using LicensingPortal.Application.Interfaces;
using LicensingPortal.Domain.Entities;
using LicensingPortal.Infrastructure.Data;
using LicensingPortal.Web.Security;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;

namespace LicensingPortal.Web.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Policy = AdminPolicyNames.ProductManage)]
[EnableRateLimiting("Admin")]
public class FeaturesController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly IAuditService _auditService;

    public FeaturesController(ApplicationDbContext context, IAuditService auditService)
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

        var features = await _context.Features
            .AsNoTracking()
            .Include(f => f.Product)
            .Where(f => !productId.HasValue || f.ProductId == productId.Value)
            .OrderBy(f => f.Product.Name)
            .ThenBy(f => f.Name)
            .ToListAsync();

        ViewBag.Products = products;
        ViewBag.SelectedProductId = productId;

        return View(features);
    }

    public async Task<IActionResult> Details(int id)
    {
        var feature = await _context.Features
            .AsNoTracking()
            .Include(f => f.Product)
            .FirstOrDefaultAsync(f => f.Id == id);

        if (feature == null)
        {
            return NotFound();
        }

        return View(feature);
    }

    public async Task<IActionResult> Create(int? productId)
    {
        await PopulateProductsAsync(productId);
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Feature feature)
    {
        if (!ModelState.IsValid)
        {
            await PopulateProductsAsync(feature.ProductId);
            return View(feature);
        }

        feature.CreatedAt = DateTime.UtcNow;
        _context.Features.Add(feature);
        await _context.SaveChangesAsync();

        await _auditService.LogAsync(nameof(Feature), feature.Id.ToString(), "Create",
            $"{{\"code\":\"{feature.Code}\",\"name\":\"{feature.Name}\"}}");

        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var feature = await _context.Features.FindAsync(id);
        if (feature == null)
        {
            return NotFound();
        }

        await PopulateProductsAsync(feature.ProductId);
        return View(feature);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Feature feature)
    {
        if (id != feature.Id)
        {
            return BadRequest();
        }

        if (!ModelState.IsValid)
        {
            await PopulateProductsAsync(feature.ProductId);
            return View(feature);
        }

        var existing = await _context.Features.FindAsync(id);
        if (existing == null)
        {
            return NotFound();
        }

        existing.ProductId = feature.ProductId;
        existing.Code = feature.Code;
        existing.Name = feature.Name;
        existing.Description = feature.Description;
        existing.IsActive = feature.IsActive;

        await _context.SaveChangesAsync();

        await _auditService.LogAsync(nameof(Feature), existing.Id.ToString(), "Update");

        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int id)
    {
        var feature = await _context.Features
            .AsNoTracking()
            .Include(f => f.Product)
            .FirstOrDefaultAsync(f => f.Id == id);

        if (feature == null)
        {
            return NotFound();
        }

        return View(feature);
    }

    [HttpPost]
    [ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var feature = await _context.Features.FindAsync(id);
        if (feature == null)
        {
            return NotFound();
        }

        _context.Features.Remove(feature);
        await _context.SaveChangesAsync();

        await _auditService.LogAsync(nameof(Feature), id.ToString(), "Delete");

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
}
