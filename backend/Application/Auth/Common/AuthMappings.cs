using SMIT.HR.Application.Auth.Dtos;
using SMIT.HR.Domain.Users;

namespace SMIT.HR.Application.Auth.Common;

internal static class AuthMappings
{
    public static AuthenticatedUserDto ToDto(this AppUser user)
    {
        return new AuthenticatedUserDto(
            user.Id,
            user.Username,
            user.Email,
            user.FirstName,
            user.LastName,
            user.FullName,
            user.Role,
            user.EmployeeId,
            user.IsActive,
            user.LastLoginAtUtc);
    }
}
