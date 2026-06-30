using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using LicensingPortal.Application.Interfaces;
using LicensingPortal.Domain.Entities;
using LicensingPortal.Domain.Enums;
using LicensingPortal.Infrastructure.Data;
using LicensingPortal.Web.Areas.Portal.ViewModels;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LicensingPortal.Web.Areas.Portal.Controllers;

[Area("Portal")]
public class AccountController : Controller
{
    private const int PasswordResetTokenHours = 2;

    private readonly ApplicationDbContext _context;
    private readonly IPasswordHasher<CustomerUser> _passwordHasher;
    private readonly IDataProtector _passwordResetProtector;
    private readonly IEmailService _emailService;
    private readonly ILogger<AccountController> _logger;

    public AccountController(
        ApplicationDbContext context,
        IPasswordHasher<CustomerUser> passwordHasher,
        IDataProtectionProvider dataProtectionProvider,
        IEmailService emailService,
        ILogger<AccountController> logger)
    {
        _context = context;
        _passwordHasher = passwordHasher;
        _passwordResetProtector = dataProtectionProvider.CreateProtector("ConsoleSoft.LicensingPortal.CustomerPasswordReset.v1");
        _emailService = emailService;
        _logger = logger;
    }

    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> Login(string? returnUrl = null)
    {
        var portalAuth = await HttpContext.AuthenticateAsync(PortalAuthDefaults.AuthenticationScheme);
        if (portalAuth.Succeeded)
        {
            return RedirectToAction("Index", "Licenses", new { area = "Portal" });
        }

        if (User.Identity?.IsAuthenticated == true)
        {
            return RedirectToAction("Index", "Dashboard", new { area = "Admin" });
        }

        ViewData["ReturnUrl"] = returnUrl;
        return View(new PortalLoginViewModel());
    }

    [HttpPost]
    [AllowAnonymous]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(PortalLoginViewModel model, string? returnUrl = null)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var email = model.Email.Trim();
        var user = await _context.CustomerUsers
            .AsNoTracking()
            .SingleOrDefaultAsync(c => c.Email == email);

        if (user == null || !user.IsActive)
        {
            ModelState.AddModelError(string.Empty, "Geçersiz e-posta veya şifre.");
            return View(model);
        }

        var result = _passwordHasher.VerifyHashedPassword(user, user.PasswordHash, model.Password);
        if (result != PasswordVerificationResult.Success)
        {
            ModelState.AddModelError(string.Empty, "Geçersiz e-posta veya şifre.");
            return View(model);
        }

        user.LastLoginAt = DateTime.UtcNow;
        _context.CustomerUsers.Update(user);
        await _context.SaveChangesAsync();

        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new(ClaimTypes.Email, user.Email),
            new(PortalAuthDefaults.CustomerIdClaimType, user.CustomerId.ToString()),
            new(ClaimTypes.Name, user.FullName)
        };

        var identity = new ClaimsIdentity(claims, PortalAuthDefaults.AuthenticationScheme);
        var principal = new ClaimsPrincipal(identity);

        await HttpContext.SignInAsync(
            PortalAuthDefaults.AuthenticationScheme,
            principal,
            new AuthenticationProperties { IsPersistent = model.RememberMe });

        if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
        {
            return Redirect(returnUrl);
        }

        return RedirectToAction("Index", "Licenses", new { area = "Portal" });
    }

    [HttpPost]
    [Authorize(AuthenticationSchemes = PortalAuthDefaults.AuthenticationScheme)]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(PortalAuthDefaults.AuthenticationScheme);
        return RedirectToAction(nameof(Login));
    }

    [HttpGet]
    [AllowAnonymous]
    public IActionResult AccessDenied()
    {
        return View();
    }

    [HttpGet]
    [AllowAnonymous]
    public IActionResult Register()
    {
        if (User.Identity?.IsAuthenticated == true)
        {
            return RedirectToAction("Index", "Dashboard", new { area = "Admin" });
        }

        return View();
    }

    [HttpPost]
    [AllowAnonymous]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(RegisterViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var email = model.Email.Trim();
        if (await _context.CustomerUsers.AnyAsync(c => c.Email == email))
        {
            ModelState.AddModelError(nameof(model.Email), "Bu e-posta adresi zaten kayıtlı.");
            return View(model);
        }

        var license = await _context.Licenses
            .AsNoTracking()
            .Include(l => l.Installation)
            .FirstOrDefaultAsync(l => l.LicenseKey == model.LicenseKey &&
                                      l.Status == LicenseStatus.Active &&
                                      !l.IsDeleted);

        if (license == null)
        {
            ModelState.AddModelError(nameof(model.LicenseKey), "Geçersiz veya aktif olmayan lisans anahtarı.");
            return View(model);
        }

        var user = new CustomerUser
        {
            CustomerId = license.Installation.CustomerId,
            Email = email,
            FirstName = model.FirstName?.Trim() ?? string.Empty,
            LastName = model.LastName?.Trim() ?? string.Empty,
            CreatedAt = DateTime.UtcNow,
            IsActive = true
        };

        user.PasswordHash = _passwordHasher.HashPassword(user, model.Password);

        _context.CustomerUsers.Add(user);
        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Login));
    }

    [HttpGet]
    [AllowAnonymous]
    public IActionResult ForgotPassword()
    {
        if (User.Identity?.IsAuthenticated == true)
        {
            return RedirectToAction("Index", "Dashboard", new { area = "Admin" });
        }

        return View();
    }

    [HttpPost]
    [AllowAnonymous]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ForgotPassword(ForgotPasswordViewModel model, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var email = model.Email.Trim();
        var user = await _context.CustomerUsers
            .AsNoTracking()
            .SingleOrDefaultAsync(c => c.Email == email && c.IsActive, cancellationToken);

        if (user != null)
        {
            var token = CreatePasswordResetToken(user);
            var resetUrl = Url.Action(
                nameof(ResetPassword),
                "Account",
                new { area = "Portal", email = user.Email, token },
                Request.Scheme);

            if (!string.IsNullOrWhiteSpace(resetUrl))
            {
                await _emailService.SendAsync(
                    user.Email,
                    "ConsoleSoft müşteri portalı şifre sıfırlama",
                    $"""
                    <p>Şifrenizi sıfırlamak için aşağıdaki bağlantıyı kullanın.</p>
                    <p><a href="{resetUrl}">Şifreyi sıfırla</a></p>
                    <p>Bu bağlantı {PasswordResetTokenHours} saat geçerlidir. Bu talebi siz oluşturmadıysanız bu e-postayı yok sayabilirsiniz.</p>
                    """,
                    cancellationToken);
            }
        }

        _logger.LogInformation("Password reset requested for {Email}", email);
        ViewBag.Message = "E-posta kayıtlıysa şifre sıfırlama bağlantısı gönderildi.";

        return View();
    }

    [HttpGet]
    [AllowAnonymous]
    public IActionResult ResetPassword(string email, string token)
    {
        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(token))
        {
            return RedirectToAction(nameof(ForgotPassword));
        }

        return View(new ResetPasswordViewModel { Email = email, Token = token });
    }

    [HttpPost]
    [AllowAnonymous]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ResetPassword(ResetPasswordViewModel model, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var email = model.Email.Trim();
        var user = await _context.CustomerUsers
            .SingleOrDefaultAsync(c => c.Email == email && c.IsActive, cancellationToken);

        if (user == null || !IsPasswordResetTokenValid(user, model.Token))
        {
            ModelState.AddModelError(string.Empty, "Şifre sıfırlama bağlantısı geçersiz veya süresi dolmuş.");
            return View(model);
        }

        user.PasswordHash = _passwordHasher.HashPassword(user, model.Password);
        await _context.SaveChangesAsync(cancellationToken);

        TempData["SuccessMessage"] = "Şifreniz güncellendi. Yeni şifrenizle giriş yapabilirsiniz.";
        return RedirectToAction(nameof(Login));
    }

    private string CreatePasswordResetToken(CustomerUser user)
    {
        var payload = new PasswordResetPayload(
            user.Id,
            user.Email,
            HashTokenStamp(user.PasswordHash),
            DateTime.UtcNow.AddHours(PasswordResetTokenHours));

        return _passwordResetProtector.Protect(JsonSerializer.Serialize(payload));
    }

    private bool IsPasswordResetTokenValid(CustomerUser user, string token)
    {
        try
        {
            var json = _passwordResetProtector.Unprotect(token);
            var payload = JsonSerializer.Deserialize<PasswordResetPayload>(json);
            if (payload == null)
            {
                return false;
            }

            return payload.CustomerUserId == user.Id &&
                   string.Equals(payload.Email, user.Email, StringComparison.OrdinalIgnoreCase) &&
                   string.Equals(payload.PasswordHashStamp, HashTokenStamp(user.PasswordHash), StringComparison.Ordinal) &&
                   payload.ExpiresAtUtc > DateTime.UtcNow;
        }
        catch (Exception ex) when (ex is CryptographicException or JsonException)
        {
            return false;
        }
    }

    private static string HashTokenStamp(string value)
    {
        var hash = SHA256.HashData(Encoding.UTF8.GetBytes(value));
        return Convert.ToHexString(hash);
    }

    private sealed record PasswordResetPayload(
        int CustomerUserId,
        string Email,
        string PasswordHashStamp,
        DateTime ExpiresAtUtc);
}
