using SMIT.HR.Domain.Users.Enums;

namespace SMIT.HR.API.Contracts.Auth;

public sealed class RegisterUserRequest
{
    public string Username { get; init; } = string.Empty;

    public string Email { get; init; } = string.Empty;

    public string Password { get; init; } = string.Empty;

    public string FirstName { get; init; } = string.Empty;

    public string LastName { get; init; } = string.Empty;

    public ApplicationUserRole Role { get; init; }

    public Guid? EmployeeId { get; init; }
}
