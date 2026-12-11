namespace ExpenseTracker.Models;

public static class AppRoles
{
    public const string Admin = "ADMIN";
    public const string User = "USER";
    public static readonly string[] All = [Admin, User];
}
