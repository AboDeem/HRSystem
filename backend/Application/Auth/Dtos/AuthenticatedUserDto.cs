using SMIT.HR.Domain.Users.Enums;

namespace SMIT.HR.Application.Auth.Dtos;

public sealed record AuthenticatedUserDto(
    Guid Id,
    string Username,
    string Email,
    string FirstName,
    string LastName,
    string FullName,
    ApplicationUserRole Role,
    Guid? EmployeeId,
    bool IsActive,
    DateTime? LastLoginAtUtc);
