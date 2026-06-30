using System.ComponentModel.DataAnnotations;

namespace LicensingPortal.Web.Areas.Admin.ViewModels;

public class LicenseRenewViewModel
{
    public int LicenseId { get; set; }

    [Required(ErrorMessage = "Lisans politikası seçilmelidir.")]
    [Display(Name = "Hedef Politika")]
    public int LicensePolicyId { get; set; }

    [Required(ErrorMessage = "Yeni bitiş tarihi girilmelidir.")]
    [Display(Name = "Yeni Bitiş Tarihi (UTC)")]
    public DateTime ExpiresAtUtc { get; set; }
}
