using System.Security.Claims;
using LicensingPortal.Domain.Entities;
using LicensingPortal.Infrastructure.Data;
using LicensingPortal.Web.Areas.Portal.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LicensingPortal.Web.Areas.Portal.Controllers;

[Area("Portal")]
[Authorize(AuthenticationSchemes = PortalAuthDefaults.AuthenticationScheme)]
public class LicensesController : Controller
{
    private readonly ApplicationDbContext _context;

    public LicensesController(ApplicationDbContext context)
    {
        _context = context;
    }

    private int CustomerId => int.Parse(User.FindFirstValue(PortalAuthDefaults.CustomerIdClaimType)!);

    public async Task<IActionResult> Index()
    {
        var licenses = await _context.Licenses
            .AsNoTracking()
            .Include(l => l.Installation)
            .ThenInclude(i => i.Product)
            .Include(l => l.LicensePolicy)
            .Where(l => l.Installation.CustomerId == CustomerId && !l.IsDeleted)
            .OrderByDescending(l => l.IssuedAtUtc)
            .ToListAsync();

        return View(licenses);
    }

    public async Task<IActionResult> Details(int id)
    {
        var license = await _context.Licenses
            .AsNoTracking()
            .Include(l => l.Installation)
            .ThenInclude(i => i.Product)
            .Include(l => l.LicensePolicy)
            .Include(l => l.Machines)
            .FirstOrDefaultAsync(l => l.Id == id &&
                                      l.Installation.CustomerId == CustomerId &&
                                      !l.IsDeleted);

        if (license == null)
        {
            return NotFound();
        }

        return View(license);
    }

    public async Task<IActionResult> History()
    {
        var licenseIds = await _context.Licenses
            .AsNoTracking()
            .Where(l => l.Installation.CustomerId == CustomerId && !l.IsDeleted)
            .Select(l => l.Id)
            .ToListAsync();

        var histories = await _context.LicenseHistories
            .AsNoTracking()
            .Include(h => h.License)
            .Where(h => licenseIds.Contains(h.LicenseId))
            .OrderByDescending(h => h.CreatedAt)
            .ToListAsync();

        var logs = await _context.ActivationLogs
            .AsNoTracking()
            .Include(a => a.License)
            .Where(a => licenseIds.Contains(a.LicenseId))
            .OrderByDescending(a => a.Timestamp)
            .ToListAsync();

        var model = new LicenseHistoryViewModel
        {
            LicenseHistories = histories,
            ActivationLogs = logs
        };

        return View(model);
    }
}
