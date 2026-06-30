using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace LicensingPortal.Web.Areas.Admin.ViewModels;

public class LicenseStep1ViewModel
{
    [Required(ErrorMessage = "Ürün seçilmelidir.")]
    [Display(Name = "Ürün")]
    public int ProductId { get; set; }

    [Required(ErrorMessage = "Müşteri seçilmelidir.")]
    [Display(Name = "Müşteri")]
    public int CustomerId { get; set; }

    [Required(ErrorMessage = "Kurulum seçilmelidir.")]
    [Display(Name = "Kurulum")]
    public int InstallationId { get; set; }

    [Required(ErrorMessage = "Lisans politikası seçilmelidir.")]
    [Display(Name = "Lisans Politikası")]
    public int LicensePolicyId { get; set; }

    public List<SelectListItem> Products { get; set; } = new();
    public List<SelectListItem> Customers { get; set; } = new();
    public List<SelectListItem> Installations { get; set; } = new();
    public List<SelectListItem> LicensePolicies { get; set; } = new();
}
