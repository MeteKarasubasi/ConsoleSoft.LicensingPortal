using System.Security.Claims;
using LicensingPortal.Application.Interfaces;
using LicensingPortal.Domain.Entities;
using LicensingPortal.Infrastructure.Data;
using LicensingPortal.Web.Areas.Portal.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace LicensingPortal.Web.Areas.Portal.Controllers;

[Area("Portal")]
[Authorize(AuthenticationSchemes = PortalAuthDefaults.AuthenticationScheme)]
public class RenewalRequestsController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly IWebhookDispatcher _webhookDispatcher;

    public RenewalRequestsController(ApplicationDbContext context, IWebhookDispatcher webhookDispatcher)
    {
        _context = context;
        _webhookDispatcher = webhookDispatcher;
    }

    private int CustomerId => int.Parse(User.FindFirstValue(PortalAuthDefaults.CustomerIdClaimType)!);

    public async Task<IActionResult> Index()
    {
        var requests = await _context.RenewalRequests
            .AsNoTracking()
            .Include(r => r.License)
            .Where(r => r.CustomerId == CustomerId && !r.IsDeleted)
            .OrderByDescending(r => r.CreatedAt)
            .ToListAsync();

        return View(requests);
    }

    public async Task<IActionResult> Create()
    {
        var model = new RenewalRequestCreateViewModel { RequestedYears = 1 };
        await PopulateLicensesAsync(model);
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(RenewalRequestCreateViewModel model)
    {
        if (!ModelState.IsValid)
        {
            await PopulateLicensesAsync(model);
            return View(model);
        }

        var ownsLicense = await _context.Licenses
            .AnyAsync(l => l.Id == model.LicenseId &&
                           l.Installation.CustomerId == CustomerId &&
                           !l.IsDeleted);

        if (!ownsLicense)
        {
            ModelState.AddModelError(nameof(model.LicenseId), "Bu lisans size ait değil.");
            await PopulateLicensesAsync(model);
            return View(model);
        }

        var request = new RenewalRequest
        {
            LicenseId = model.LicenseId,
            CustomerId = CustomerId,
            RequestedYears = model.RequestedYears,
            Status = "Pending",
            CreatedAt = DateTime.UtcNow
        };

        _context.RenewalRequests.Add(request);
        await _context.SaveChangesAsync();

        await _webhookDispatcher.DispatchAsync("renewal.requested", new
        {
            request.Id,
            request.RequestedYears,
            request.CustomerId,
            model.LicenseId
        });

        return RedirectToAction(nameof(Index));
    }

    private async Task PopulateLicensesAsync(RenewalRequestCreateViewModel model)
    {
        var licenses = await _context.Licenses
            .AsNoTracking()
            .Include(l => l.Installation)
            .ThenInclude(i => i.Product)
            .Where(l => l.Installation.CustomerId == CustomerId && !l.IsDeleted)
            .OrderByDescending(l => l.IssuedAtUtc)
            .ToListAsync();

        model.Licenses = licenses.Select(l => new SelectListItem
        {
            Value = l.Id.ToString(),
            Text = $"{l.LicenseKey} - {l.Installation.Product.Name}"
        }).ToList();
    }
}
