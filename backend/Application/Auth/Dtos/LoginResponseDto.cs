namespace SMIT.HR.Application.Auth.Dtos;

public sealed record LoginResponseDto(
    string AccessToken,
    DateTime ExpiresAtUtc,
    AuthenticatedUserDto User);
