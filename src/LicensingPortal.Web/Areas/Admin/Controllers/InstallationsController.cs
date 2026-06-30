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
[Authorize(Policy = AdminPolicyNames.LicenseOperations)]
[EnableRateLimiting("Admin")]
public class InstallationsController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly IAuditService _auditService;

    public InstallationsController(ApplicationDbContext context, IAuditService auditService)
    {
        _context = context;
        _auditService = auditService;
    }

    public async Task<IActionResult> Index()
    {
        var installations = await _context.Installations
            .AsNoTracking()
            .Include(i => i.Customer)
            .Include(i => i.Product)
            .OrderByDescending(i => i.CreatedAt)
            .ToListAsync();
        return View(installations);
    }

    public async Task<IActionResult> Details(int id)
    {
        var installation = await _context.Installations
            .AsNoTracking()
            .Include(i => i.Customer)
            .Include(i => i.Product)
            .Include(i => i.Licenses)
            .FirstOrDefaultAsync(i => i.Id == id);

        if (installation == null)
        {
            return NotFound();
        }

        return View(installation);
    }

    public async Task<IActionResult> Create()
    {
        await PopulateDropdownsAsync();
        return View(new Installation { InstallationId = string.Empty });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Installation installation)
    {
        ModelState.Remove(nameof(Installation.Product));
        ModelState.Remove(nameof(Installation.Customer));

        if (string.IsNullOrWhiteSpace(installation.InstallationId))
        {
            installation.InstallationId = Guid.NewGuid().ToString("N");
            ModelState.Remove(nameof(Installation.InstallationId));
        }

        if (!ModelState.IsValid)
        {
            await PopulateDropdownsAsync();
            return View(installation);
        }

        installation.CreatedAt = DateTime.UtcNow;
        installation.IsActive = true;
        _context.Installations.Add(installation);
        await _context.SaveChangesAsync();

        await _auditService.LogAsync(nameof(Installation), installation.Id.ToString(), "Create",
            $"{{\"name\":\"{installation.Name}\"}}");

        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var installation = await _context.Installations.FindAsync(id);
        if (installation == null)
        {
            return NotFound();
        }

        await PopulateDropdownsAsync();
        return View(installation);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Installation installation)
    {
        if (id != installation.Id)
        {
            return BadRequest();
        }

        ModelState.Remove(nameof(Installation.Product));
        ModelState.Remove(nameof(Installation.Customer));

        if (!ModelState.IsValid)
        {
            await PopulateDropdownsAsync();
            return View(installation);
        }

        var existing = await _context.Installations.FindAsync(id);
        if (existing == null)
        {
            return NotFound();
        }

        existing.Name = installation.Name;
        existing.Environment = installation.Environment;
        existing.HardwareFingerprint = installation.HardwareFingerprint;
        existing.IpAddress = installation.IpAddress;
        existing.IsActive = installation.IsActive;
        existing.ProductId = installation.ProductId;
        existing.CustomerId = installation.CustomerId;

        await _context.SaveChangesAsync();

        await _auditService.LogAsync(nameof(Installation), existing.Id.ToString(), "Update");

        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int id)
    {
        var installation = await _context.Installations
            .AsNoTracking()
            .Include(i => i.Customer)
            .Include(i => i.Product)
            .FirstOrDefaultAsync(i => i.Id == id);

        if (installation == null)
        {
            return NotFound();
        }

        return View(installation);
    }

    [HttpPost]
    [ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var installation = await _context.Installations
            .Include(i => i.Licenses)
            .FirstOrDefaultAsync(i => i.Id == id);

        if (installation == null)
        {
            return NotFound();
        }

        _context.Licenses.RemoveRange(installation.Licenses);
        _context.Installations.Remove(installation);
        await _context.SaveChangesAsync();

        await _auditService.LogAsync(nameof(Installation), id.ToString(), "Delete");

        return RedirectToAction(nameof(Index));
    }

    private async Task PopulateDropdownsAsync()
    {
        var customers = await _context.Customers
            .AsNoTracking()
            .OrderBy(c => c.Name)
            .ToListAsync();

        var products = await _context.Products
            .AsNoTracking()
            .Where(p => p.IsActive)
            .OrderBy(p => p.Name)
            .ToListAsync();

        ViewBag.Customers = customers.Select(c => new SelectListItem
        {
            Value = c.Id.ToString(),
            Text = c.Name
        }).ToList();

        ViewBag.Products = products.Select(p => new SelectListItem
        {
            Value = p.Id.ToString(),
            Text = p.Name
        }).ToList();
    }
}
