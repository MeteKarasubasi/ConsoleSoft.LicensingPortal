using LicensingPortal.Domain.Entities;

namespace LicensingPortal.Web.Areas.Admin.ViewModels;

public class ManageRoleUsersViewModel
{
    public string RoleId { get; set; } = string.Empty;
    public string RoleName { get; set; } = string.Empty;
    public List<PortalUser> Members { get; set; } = new();
    public List<PortalUser> NonMembers { get; set; } = new();
}
