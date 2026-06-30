using System.Security.Cryptography;
using System.Text;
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
public class ApiKeysController : Controller
{
    private readonly ApplicationDbContext _context;

    public ApiKeysController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var keys = await _context.ApiKeys
            .AsNoTracking()
            .OrderByDescending(k => k.CreatedAt)
            .ToListAsync();

        return View(keys);
    }

    public IActionResult Create()
    {
        return View(new ApiKeyCreateViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(ApiKeyCreateViewModel model)
    {
        var selectedScopes = NormalizeScopes(model.SelectedScopes);
        if (selectedScopes.Count == 0)
        {
            ModelState.AddModelError(nameof(model.SelectedScopes), "En az bir yetki seçmelisiniz.");
        }

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var plainKey = GenerateApiKey();
        var separatorIndex = plainKey.IndexOf('_');
        var secret = plainKey.Substring(separatorIndex + 1);
        var prefix = GetKeyPrefix(secret);

        var apiKey = new ApiKey
        {
            Name = model.Name,
            Scopes = string.Join(", ", selectedScopes),
            KeyPrefix = prefix,
            KeyHash = ComputeHash(secret),
            CreatedBy = User.Identity?.Name ?? "system",
            ExpiresAt = model.ExpiresAt,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        _context.ApiKeys.Add(apiKey);
        await _context.SaveChangesAsync();

        return View("Created", new ApiKeyCreatedViewModel(
            apiKey.Name,
            plainKey,
            apiKey.KeyPrefix,
            apiKey.Scopes,
            apiKey.ExpiresAt));
    }

    private static List<string> NormalizeScopes(IEnumerable<string>? selectedScopes)
    {
        var allowedScopes = ApiKeyCreateViewModel.AvailableScopes
            .Select(s => s.Value)
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        return selectedScopes?
            .Where(s => allowedScopes.Contains(s))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .OrderBy(s => s, StringComparer.OrdinalIgnoreCase)
            .ToList() ?? [];
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Revoke(int id)
    {
        var apiKey = await _context.ApiKeys.FindAsync(id);
        if (apiKey == null)
        {
            return NotFound();
        }

        apiKey.IsActive = false;
        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int id)
    {
        var apiKey = await _context.ApiKeys
            .AsNoTracking()
            .FirstOrDefaultAsync(k => k.Id == id);

        if (apiKey == null)
        {
            return NotFound();
        }

        return View(apiKey);
    }

    [HttpPost]
    [ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var apiKey = await _context.ApiKeys.FindAsync(id);
        if (apiKey == null)
        {
            return NotFound();
        }

        _context.ApiKeys.Remove(apiKey);
        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }

    private static string GenerateApiKey()
    {
        const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789";
        var sb = new StringBuilder("lp_");
        var buffer = new byte[32];

        using var rng = RandomNumberGenerator.Create();
        rng.GetBytes(buffer);

        for (int i = 0; i < 32; i++)
        {
            sb.Append(chars[buffer[i] % chars.Length]);
        }

        return sb.ToString();
    }

    private static string ComputeHash(string input)
    {
        var hash = SHA256.HashData(Encoding.UTF8.GetBytes(input));
        return BitConverter.ToString(hash).Replace("-", string.Empty).ToLowerInvariant();
    }

    private static string GetKeyPrefix(string secret)
    {
        const int prefixLength = 10;
        return secret.Length <= prefixLength ? secret : secret[..prefixLength];
    }
}
