namespace EOP.Domain.Identity.Enums;

public enum AuditAction
{
    Created = 0,
    Updated = 1,
    Deleted = 2,
    Restored = 3,
    StatusChanged = 4,
    PermissionChanged = 5,
    Login = 6,
    Logout = 7,
    LoginFailed = 8,
    PasswordChanged = 9
}
