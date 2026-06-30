namespace LicensingPortal.Web.Areas.Admin.ViewModels;

public class ProductLicenseSummaryViewModel
{
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public int ActiveLicenseCount { get; set; }
    public int TotalLicenseCount { get; set; }
}
