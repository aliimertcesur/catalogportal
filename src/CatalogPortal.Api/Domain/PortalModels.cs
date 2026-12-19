namespace CatalogPortal.Api.Domain;

public sealed record StaffMember(
    string StaffCode,
    string FullName,
    string Department,
    string RoleTitle,
    string Email,
    bool IsActive);

public sealed record CatalogServiceItem(
    string ServiceCode,
    string Title,
    string Division,
    string OwnerStaffCode,
    double MonthlyCostUsd,
    double SlaTargetPct,
    bool IsActive);

public sealed record PortalSummary(
    int TotalStaff,
    int ActiveStaff,
    int TotalServices,
    double MonthlyRunRateUsd,
    double AverageSlaPct,
    int DepartmentCount);
