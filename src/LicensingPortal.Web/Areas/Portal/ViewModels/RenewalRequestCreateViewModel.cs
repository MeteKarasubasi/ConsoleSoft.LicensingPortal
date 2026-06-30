using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace LicensingPortal.Web.Areas.Portal.ViewModels;

public class RenewalRequestCreateViewModel
{
    [Required(ErrorMessage = "Lisans seçilmelidir.")]
    [Display(Name = "Lisans")]
    public int LicenseId { get; set; }

    [Required(ErrorMessage = "Yıl sayısı seçilmelidir.")]
    [Range(1, 5, ErrorMessage = "1 ile 5 yıl arası seçebilirsiniz.")]
    [Display(Name = "Talep Edilen Yıl")]
    public int RequestedYears { get; set; } = 1;

    public List<SelectListItem> Licenses { get; set; } = new();
}
