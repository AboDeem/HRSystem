namespace SMIT.HR.Infrastructure.Authentication;

public sealed class SeedOptions
{
    public const string SectionName = "SeedData:DefaultAdmin";

    public bool Enabled { get; init; } = true;

    public string Username { get; init; } = "admin";

    public string Email { get; init; } = "admin@smit.local";

    public string Password { get; init; } = string.Empty;

    public string FirstName { get; init; } = "System";

    public string LastName { get; init; } = "Administrator";
}
