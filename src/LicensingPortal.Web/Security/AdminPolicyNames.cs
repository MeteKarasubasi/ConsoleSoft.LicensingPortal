namespace LicensingPortal.Web.Security;

public static class AdminPolicyNames
{
    public const string AdminAccess = nameof(AdminAccess);
    public const string LicenseOperations = nameof(LicenseOperations);
    public const string ProductManage = nameof(ProductManage);
    public const string SecurityManage = nameof(SecurityManage);
    public const string ReportsRead = nameof(ReportsRead);
    public const string AuditRead = nameof(AuditRead);

    public const string Admin = nameof(Admin);
    public const string Operator = nameof(Operator);
    public const string Support = nameof(Support);
    public const string Auditor = nameof(Auditor);

    public static readonly string[] StandardRoles = [Admin, Operator, Support, Auditor];
}
