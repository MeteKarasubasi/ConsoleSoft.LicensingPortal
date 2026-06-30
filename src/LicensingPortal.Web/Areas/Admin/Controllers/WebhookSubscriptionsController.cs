using LicensingPortal.Domain.Entities;
using LicensingPortal.Infrastructure.Data;
using LicensingPortal.Web.Areas.Admin.ViewModels;
using LicensingPortal.Web.Security;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;

namespace LicensingPortal.Web.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Policy = AdminPolicyNames.SecurityManage)]
[EnableRateLimiting("Admin")]
public class WebhookSubscriptionsController : Controller
{
    private readonly ApplicationDbContext _context;

    public WebhookSubscriptionsController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var subscriptions = await _context.WebhookSubscriptions
            .AsNoTracking()
            .OrderByDescending(s => s.CreatedAt)
            .ToListAsync();

        return View(subscriptions);
    }

    public IActionResult Create()
    {
        return View(new WebhookSubscriptionEditViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(WebhookSubscriptionEditViewModel model)
    {
        model.Events = NormalizeEvents(model.SelectedEvents);

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        if (string.IsNullOrWhiteSpace(model.Events))
        {
            ModelState.AddModelError(nameof(model.SelectedEvents), "En az bir olay seçilmelidir.");
            return View(model);
        }

        var subscription = new WebhookSubscription
        {
            Url = model.Url,
            Events = model.Events,
            Secret = model.Secret,
            IsActive = model.IsActive,
            CreatedAt = DateTime.UtcNow
        };

        _context.WebhookSubscriptions.Add(subscription);
        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var subscription = await _context.WebhookSubscriptions.FindAsync(id);
        if (subscription == null)
        {
            return NotFound();
        }

        var model = new WebhookSubscriptionEditViewModel
        {
            Id = subscription.Id,
            Url = subscription.Url,
            Events = subscription.Events,
            SelectedEvents = ParseEvents(subscription.Events),
            Secret = subscription.Secret,
            IsActive = subscription.IsActive
        };

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, WebhookSubscriptionEditViewModel model)
    {
        model.Events = NormalizeEvents(model.SelectedEvents);

        if (id != model.Id)
        {
            return BadRequest();
        }

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        if (string.IsNullOrWhiteSpace(model.Events))
        {
            ModelState.AddModelError(nameof(model.SelectedEvents), "En az bir olay seçilmelidir.");
            return View(model);
        }

        var subscription = await _context.WebhookSubscriptions.FindAsync(id);
        if (subscription == null)
        {
            return NotFound();
        }

        subscription.Url = model.Url;
        subscription.Events = model.Events;
        subscription.Secret = model.Secret;
        subscription.IsActive = model.IsActive;

        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int id)
    {
        var subscription = await _context.WebhookSubscriptions
            .AsNoTracking()
            .FirstOrDefaultAsync(s => s.Id == id);

        if (subscription == null)
        {
            return NotFound();
        }

        return View(subscription);
    }

    [HttpPost]
    [ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var subscription = await _context.WebhookSubscriptions.FindAsync(id);
        if (subscription == null)
        {
            return NotFound();
        }

        _context.WebhookSubscriptions.Remove(subscription);
        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }

    private static string NormalizeEvents(IEnumerable<string>? selectedEvents)
    {
        var allowedEvents = WebhookSubscriptionEditViewModel.AvailableEvents
            .Select(e => e.Value)
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        var events = (selectedEvents ?? [])
            .Where(e => !string.IsNullOrWhiteSpace(e))
            .Select(e => e.Trim())
            .Where(allowedEvents.Contains)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();

        return events.Contains("*", StringComparer.OrdinalIgnoreCase)
            ? "*"
            : string.Join(", ", events);
    }

    private static List<string> ParseEvents(string events)
    {
        if (string.Equals(events, "*", StringComparison.OrdinalIgnoreCase))
        {
            return ["*"];
        }

        return events
            .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .ToList();
    }
}
