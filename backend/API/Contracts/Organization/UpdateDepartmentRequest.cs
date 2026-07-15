namespace SMIT.HR.API.Contracts.Organization;

public sealed class UpdateDepartmentRequest
{
    public string Code { get; init; } = string.Empty;

    public string NameEnglish { get; init; } = string.Empty;

    public string NameArabic { get; init; } = string.Empty;

    public string? Description { get; init; }

    public bool IsActive { get; init; } = true;
}
