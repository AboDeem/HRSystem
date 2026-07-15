namespace SMIT.HR.API.Contracts.Organization;

public sealed class CreateBranchRequest
{
    public string Code { get; init; } = string.Empty;

    public string NameEnglish { get; init; } = string.Empty;

    public string NameArabic { get; init; } = string.Empty;

    public string City { get; init; } = string.Empty;

    public string? Address { get; init; }
}
