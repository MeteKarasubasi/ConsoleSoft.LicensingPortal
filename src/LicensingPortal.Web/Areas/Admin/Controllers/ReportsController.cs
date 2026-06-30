using LicensingPortal.Domain.Entities;
using LicensingPortal.Domain.Enums;
using LicensingPortal.Infrastructure.Data;
using LicensingPortal.Web.Areas.Admin.ViewModels;
using LicensingPortal.Web.Security;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;

namespace LicensingPortal.Web.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Policy = AdminPolicyNames.ReportsRead)]
[EnableRateLimiting("Admin")]
public class ReportsController : Controller
{
    private readonly ApplicationDbContext _context;

    public ReportsController(ApplicationDbContext context)
    {
        _context = context;
    }

    public IActionResult Index()
    {
        return View();
    }

    public async Task<IActionResult> Expired()
    {
        var now = DateTime.UtcNow;
        var licenses = await _context.Licenses
            .AsNoTracking()
            .Include(l => l.Installation)
            .ThenInclude(i => i!.Customer)
            .Include(l => l.LicensePolicy)
            .Where(l => l.ExpiresAtUtc < now && !l.IsDeleted)
            .OrderBy(l => l.ExpiresAtUtc)
            .ToListAsync();

        return View(licenses);
    }

    public async Task<IActionResult> Expiring(int days = 30)
    {
        var now = DateTime.UtcNow;
        var end = now.AddDays(days);

        var licenses = await _context.Licenses
            .AsNoTracking()
            .Include(l => l.Installation)
            .ThenInclude(i => i!.Customer)
            .Include(l => l.LicensePolicy)
            .Where(l => l.ExpiresAtUtc >= now && l.ExpiresAtUtc <= end && !l.IsDeleted)
            .OrderBy(l => l.ExpiresAtUtc)
            .ToListAsync();

        ViewBag.Days = days;
        return View(licenses);
    }

    public async Task<IActionResult> ByProduct()
    {
        var rows = await _context.Products
            .AsNoTracking()
            .Select(p => new ProductLicenseSummaryViewModel
            {
                ProductId = p.Id,
                ProductName = p.Name,
                ActiveLicenseCount = p.Licenses.Count(l => l.Status == LicenseStatus.Active && !l.IsDeleted),
                TotalLicenseCount = p.Licenses.Count(l => !l.IsDeleted)
            })
            .OrderBy(p => p.ProductName)
            .ToListAsync();

        return View(rows);
    }
}
