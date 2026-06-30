using LicensingPortal.Domain.Entities;
using System.ComponentModel.DataAnnotations;

namespace LicensingPortal.Web.Areas.Admin.ViewModels;

public class LicenseStep2ViewModel
{
    public int ProductId { get; set; }
    public int CustomerId { get; set; }
    public int InstallationId { get; set; }
    public int LicensePolicyId { get; set; }

    [Required(ErrorMessage = "Maksimum kullanıcı sayısı girilmelidir.")]
    [Range(1, int.MaxValue, ErrorMessage = "En az 1 kullanıcı olmalıdır.")]
    [Display(Name = "Maksimum Kullanıcı")]
    public int MaxUsers { get; set; }

    [Required(ErrorMessage = "Maksimum makine sayısı girilmelidir.")]
    [Range(1, int.MaxValue, ErrorMessage = "En az 1 makine olmalıdır.")]
    [Display(Name = "Maksimum Makine")]
    public int MaxMachines { get; set; }

    [Display(Name = "Aktif Modüller")]
    public List<string> SelectedModules { get; set; } = new();

    [Display(Name = "Notlar")]
    [MaxLength(500)]
    public string Notes { get; set; } = string.Empty;

    public List<Feature> AvailableFeatures { get; set; } = new();
}
