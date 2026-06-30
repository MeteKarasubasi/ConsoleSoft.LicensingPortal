using System.ComponentModel.DataAnnotations;

namespace LicensingPortal.Web.Areas.Admin.Models;

public class ProductViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Ürün adı zorunludur.")]
    [StringLength(100, ErrorMessage = "Ürün adı en fazla 100 karakter olabilir.")]
    [Display(Name = "Ürün Adı")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Ürün kodu zorunludur.")]
    [StringLength(50, ErrorMessage = "Ürün kodu en fazla 50 karakter olabilir.")]
    [Display(Name = "Ürün Kodu")]
    public string Code { get; set; } = string.Empty;

    [StringLength(500, ErrorMessage = "Açıklama en fazla 500 karakter olabilir.")]
    [Display(Name = "Açıklama")]
    public string Description { get; set; } = string.Empty;

    [Display(Name = "Ortak Anahtar (PEM)")]
    [DataType(DataType.MultilineText)]
    public string PublicKeyPem { get; set; } = string.Empty;

    [Display(Name = "Aktif")]
    public bool IsActive { get; set; } = true;
}
