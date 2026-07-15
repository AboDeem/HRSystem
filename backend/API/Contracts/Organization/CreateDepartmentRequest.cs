namespace SMIT.HR.API.Contracts.Organization;

public sealed class CreateDepartmentRequest
{
    public string Code { get; init; } = string.Empty;

    public string NameEnglish { get; init; } = string.Empty;

    public string NameArabic { get; init; } = string.Empty;

    public string? Description { get; init; }
}
