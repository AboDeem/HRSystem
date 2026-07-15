namespace SMIT.HR.Application.Common.Security;

public static class AuthorizationPolicies
{
    public const string AnyAuthenticatedUser = nameof(AnyAuthenticatedUser);
    public const string AdminOnly = nameof(AdminOnly);
    public const string HrOrAdmin = nameof(HrOrAdmin);
}
