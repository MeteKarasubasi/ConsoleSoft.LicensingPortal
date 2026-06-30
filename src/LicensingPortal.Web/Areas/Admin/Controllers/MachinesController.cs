using LicensingPortal.Application.Interfaces;
using LicensingPortal.Domain.Entities;
using LicensingPortal.Infrastructure.Data;
using LicensingPortal.Web.Security;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;

namespace LicensingPortal.Web.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Policy = AdminPolicyNames.LicenseOperations)]
[EnableRateLimiting("Admin")]
public class MachinesController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly IAuditService _auditService;
    private readonly IWebhookDispatcher _webhookDispatcher;

    public MachinesController(ApplicationDbContext context, IAuditService auditService, IWebhookDispatcher webhookDispatcher)
    {
        _context = context;
        _auditService = auditService;
        _webhookDispatcher = webhookDispatcher;
    }

    public async Task<IActionResult> Index(int? licenseId)
    {
        var machines = await _context.Machines
            .AsNoTracking()
            .Include(m => m.License)
            .ThenInclude(l => l!.Installation)
            .ThenInclude(i => i!.Customer)
            .Where(m => !licenseId.HasValue || m.LicenseId == licenseId.Value)
            .OrderByDescending(m => m.ActivatedAt)
            .ToListAsync();

        ViewBag.SelectedLicenseId = licenseId;
        return View(machines);
    }

    public async Task<IActionResult> Details(int id)
    {
        var machine = await _context.Machines
            .AsNoTracking()
            .Include(m => m.License)
            .ThenInclude(l => l!.Installation)
            .ThenInclude(i => i!.Customer)
            .FirstOrDefaultAsync(m => m.Id == id);

        if (machine == null)
        {
            return NotFound();
        }

        return View(machine);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Deactivate(int id)
    {
        var machine = await _context.Machines
            .Include(m => m.License)
            .ThenInclude(l => l!.Installation)
            .FirstOrDefaultAsync(m => m.Id == id);

        if (machine == null)
        {
            return NotFound();
        }

        machine.IsActive = false;
        machine.UpdatedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync();

        await _webhookDispatcher.DispatchAsync("machine.deactivated", new
        {
            MachineId = machine.Id,
            MachineFingerprint = machine.Fingerprint,
            MachineName = machine.Name,
            LicenseKey = machine.License.LicenseKey,
            InstallationId = machine.License.Installation.InstallationId,
            DeactivatedAt = DateTime.UtcNow
        });

        await _auditService.LogAsync(nameof(Machine), machine.Id.ToString(), "Deactivate",
            $"{{\"licenseId\":{machine.LicenseId},\"fingerprint\":\"{machine.Fingerprint}\"}}");

        return RedirectToAction(nameof(Index), new { licenseId = machine.LicenseId });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var machine = await _context.Machines
            .Include(m => m.License)
            .ThenInclude(l => l!.Installation)
            .FirstOrDefaultAsync(m => m.Id == id);

        if (machine == null)
        {
            return NotFound();
        }

        var licenseId = machine.LicenseId;
        var fingerprint = machine.Fingerprint;
        var name = machine.Name;
        var licenseKey = machine.License.LicenseKey;
        var installationId = machine.License.Installation.InstallationId;

        _context.Machines.Remove(machine);
        await _context.SaveChangesAsync();

        await _webhookDispatcher.DispatchAsync("machine.deleted", new
        {
            MachineId = id,
            MachineFingerprint = fingerprint,
            MachineName = name,
            LicenseKey = licenseKey,
            InstallationId = installationId,
            DeletedAt = DateTime.UtcNow
        });

        await _auditService.LogAsync(nameof(Machine), id.ToString(), "Delete",
            $"{{\"licenseId\":{licenseId},\"fingerprint\":\"{fingerprint}\"}}");

        return RedirectToAction(nameof(Index), new { licenseId });
    }
}
