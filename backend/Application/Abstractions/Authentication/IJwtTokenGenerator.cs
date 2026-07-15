using SMIT.HR.Application.Auth.Dtos;
using SMIT.HR.Domain.Users;

namespace SMIT.HR.Application.Abstractions.Authentication;

public interface IJwtTokenGenerator
{
    LoginResponseDto Generate(AppUser user);
}
