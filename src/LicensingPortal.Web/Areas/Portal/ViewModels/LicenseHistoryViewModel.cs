using LicensingPortal.Domain.Entities;

namespace LicensingPortal.Web.Areas.Portal.ViewModels;

public class LicenseHistoryViewModel
{
    public IReadOnlyList<LicenseHistory> LicenseHistories { get; set; } = new List<LicenseHistory>();
    public IReadOnlyList<ActivationLog> ActivationLogs { get; set; } = new List<ActivationLog>();
}
