namespace RequestApproval.Domain.Constants;

public static class RoleNames
{
    public const string Employee = "Employee";
    public const string Manager = "Manager";
    public const string Finance = "Finance";

    public static readonly string[] All =
    [
        Employee,
        Manager,
        Finance
    ];
}