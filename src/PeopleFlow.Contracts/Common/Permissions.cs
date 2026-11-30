namespace PeopleFlow.Contracts.Common;

public static class Permissions
{
    public const string CompaniesManage = "Companies.Manage";
    public const string EmployeesView = "Employees.View";
    public const string EmployeesCreate = "Employees.Create";
    public const string EmployeesUpdate = "Employees.Update";
    public const string EmployeesArchive = "Employees.Archive";
    public const string EmployeesExport = "Employees.Export";
    public const string ImportsCreate = "Imports.Create";
    public const string ImportsProcess = "Imports.Process";
    public const string ImportsResolveIdentity = "Imports.ResolveIdentity";
    public const string ImportsSelectFieldSource = "Imports.SelectFieldSource";
    public const string ImportsCommit = "Imports.Commit";
    public const string AttendanceImport = "Attendance.Import";
    public const string AttendanceReview = "Attendance.Review";
    public const string AttendanceAdjust = "Attendance.Adjust";
    public const string AttendanceFinalize = "Attendance.Finalize";
    public const string LeavesViewOwn = "Leaves.ViewOwn";
    public const string LeavesRequestOwn = "Leaves.RequestOwn";
    public const string LeavesManage = "Leaves.Manage";
    public const string LeavesApprove = "Leaves.Approve";
    public const string PerformanceManage = "Performance.Manage";
    public const string AuditView = "Audit.View";
    public const string AuditReview = "Audit.Review";
    public const string AuditFlag = "Audit.Flag";
    public const string AuditViewSensitive = "Audit.ViewSensitive";
    public const string UsersManage = "Users.Manage";
    public const string RolesManage = "Roles.Manage";
    public const string CompanySettingsManage = "CompanySettings.Manage";
}