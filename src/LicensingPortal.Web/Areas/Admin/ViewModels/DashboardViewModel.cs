using LicensingPortal.Domain.Entities;

namespace LicensingPortal.Web.Areas.Admin.ViewModels;

public class DashboardViewModel
{
    public int ActiveLicenses { get; set; }
    public int TotalCustomers { get; set; }
    public int ActiveInstallations { get; set; }
    public int ActiveProducts { get; set; }
    public int ExpiringLicenses { get; set; }
    public int PendingRenewalRequests { get; set; }
    public List<ActivationLog> RecentActivations { get; set; } = new();
}
