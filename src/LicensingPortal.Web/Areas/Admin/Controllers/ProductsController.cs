using LicensingPortal.Application.Interfaces;
using LicensingPortal.Domain.Entities;
using LicensingPortal.Domain.Interfaces;
using LicensingPortal.Infrastructure.Data;
using LicensingPortal.Web.Areas.Admin.Models;
using LicensingPortal.Web.Security;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;

namespace LicensingPortal.Web.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Policy = AdminPolicyNames.ProductManage)]
[EnableRateLimiting("Admin")]
public class ProductsController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly ILicenseGeneratorService _licenseGenerator;
    private readonly IAuditService _auditService;
    private readonly ILogger<ProductsController> _logger;

    public ProductsController(
        ApplicationDbContext context,
        ILicenseGeneratorService licenseGenerator,
        IAuditService auditService,
        ILogger<ProductsController> logger)
    {
        _context = context;
        _licenseGenerator = licenseGenerator;
        _auditService = auditService;
        _logger = logger;
    }

    public async Task<IActionResult> Index()
    {
        var products = await _context.Products
            .AsNoTracking()
            .AsSplitQuery()
            .Include(p => p.Policies)
            .Include(p => p.Features)
            .OrderBy(p => p.Name)
            .ToListAsync();

        return View(products);
    }

    public IActionResult Create()
    {
        return View(new ProductViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(ProductViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        model.Code = model.Code.ToUpperInvariant().Trim();

        if (await _context.Products.AnyAsync(p => p.Code == model.Code))
        {
            ModelState.AddModelError(nameof(model.Code), "Bu ürün kodu zaten kullanılıyor.");
            return View(model);
        }

        if (string.IsNullOrWhiteSpace(model.PublicKeyPem))
        {
            var (_, publicKeyPem) = await _licenseGenerator.GenerateKeyPairAsync();
            model.PublicKeyPem = publicKeyPem;

            _logger.LogWarning(
                "A new RSA key pair was generated for product {ProductCode}. The private key must be saved securely; it is not stored in the database.",
                model.Code);
        }

        var product = new Product
        {
            Name = model.Name.Trim(),
            Code = model.Code,
            Description = model.Description?.Trim() ?? string.Empty,
            PublicKeyPem = model.PublicKeyPem.Trim(),
            IsActive = model.IsActive,
            CreatedAt = DateTime.UtcNow
        };

        _context.Products.Add(product);
        await _context.SaveChangesAsync();

        await _auditService.LogAsync(nameof(Product), product.Id.ToString(), "Create",
            $"{{\"code\":\"{product.Code}\",\"name\":\"{product.Name}\"}}");

        return RedirectToAction(nameof(Created), new { id = product.Id });
    }

    public async Task<IActionResult> Created(int id)
    {
        var product = await _context.Products
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.Id == id);

        if (product == null)
        {
            return NotFound();
        }

        return View(product);
    }

    public async Task<IActionResult> Edit(int id)
    {
        var product = await _context.Products.FindAsync(id);
        if (product == null)
        {
            return NotFound();
        }

        var model = new ProductViewModel
        {
            Id = product.Id,
            Name = product.Name,
            Code = product.Code,
            Description = product.Description,
            PublicKeyPem = product.PublicKeyPem,
            IsActive = product.IsActive
        };

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, ProductViewModel model)
    {
        if (id != model.Id)
        {
            return BadRequest();
        }

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        model.Code = model.Code.ToUpperInvariant().Trim();

        if (await _context.Products.AnyAsync(p => p.Code == model.Code && p.Id != id))
        {
            ModelState.AddModelError(nameof(model.Code), "Bu ürün kodu zaten kullanılıyor.");
            return View(model);
        }

        var product = await _context.Products.FindAsync(id);
        if (product == null)
        {
            return NotFound();
        }

        product.Name = model.Name.Trim();
        product.Code = model.Code;
        product.Description = model.Description?.Trim() ?? string.Empty;
        product.PublicKeyPem = model.PublicKeyPem.Trim();
        product.IsActive = model.IsActive;

        await _context.SaveChangesAsync();

        await _auditService.LogAsync(nameof(Product), product.Id.ToString(), "Update");

        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int id)
    {
        var product = await _context.Products
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.Id == id);

        if (product == null)
        {
            return NotFound();
        }

        var hasActiveLicenses = await _context.Licenses
            .AnyAsync(l => l.Installation.ProductId == id && !l.IsDeleted);

        ViewBag.HasActiveLicenses = hasActiveLicenses;
        return View(product);
    }

    [HttpPost]
    [ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var hasActiveLicenses = await _context.Licenses
            .AnyAsync(l => l.Installation.ProductId == id && !l.IsDeleted);

        if (hasActiveLicenses)
        {
            return BadRequest("Aktif lisansları olan bir ürün silinemez.");
        }

        var product = await _context.Products.FindAsync(id);
        if (product == null)
        {
            return NotFound();
        }

        product.IsActive = false;
        await _context.SaveChangesAsync();

        await _auditService.LogAsync(nameof(Product), id.ToString(), "SoftDelete");

        return RedirectToAction(nameof(Index));
    }
}
