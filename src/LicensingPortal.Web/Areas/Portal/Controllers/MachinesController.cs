using System.Security.Claims;
using LicensingPortal.Domain.Entities;
using LicensingPortal.Infrastructure.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LicensingPortal.Web.Areas.Portal.Controllers;

[Area("Portal")]
[Authorize(AuthenticationSchemes = PortalAuthDefaults.AuthenticationScheme)]
public class MachinesController : Controller
{
    private readonly ApplicationDbContext _context;

    public MachinesController(ApplicationDbContext context)
    {
        _context = context;
    }

    private int CustomerId => int.Parse(User.FindFirstValue(PortalAuthDefaults.CustomerIdClaimType)!);

    public async Task<IActionResult> Index()
    {
        var machines = await _context.Machines
            .AsNoTracking()
            .Include(m => m.License)
            .ThenInclude(l => l!.Installation)
            .ThenInclude(i => i!.Product)
            .Where(m => m.License.Installation.CustomerId == CustomerId && !m.IsDeleted)
            .OrderByDescending(m => m.ActivatedAt)
            .ToListAsync();

        return View(machines);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Deactivate(int id)
    {
        var machine = await _context.Machines
            .Include(m => m.License)
            .ThenInclude(l => l!.Installation)
            .FirstOrDefaultAsync(m => m.Id == id && !m.IsDeleted);

        if (machine == null || machine.License.Installation.CustomerId != CustomerId)
        {
            return NotFound();
        }

        machine.IsActive = false;
        machine.UpdatedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }
}
