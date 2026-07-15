using SMIT.HR.Domain.Employees.Enums;

namespace SMIT.HR.API.Contracts.Employees;

public sealed class UpdateEmployeeRequest
{
    public string EmployeeNumber { get; init; } = string.Empty;

    public string FullNameEnglish { get; init; } = string.Empty;

    public string FullNameArabic { get; init; } = string.Empty;

    public DocumentType DocumentType { get; init; }

    public string DocumentNumber { get; init; } = string.Empty;

    public DateOnly DateOfBirth { get; init; }

    public DateOnly HireDate { get; init; }

    public Gender Gender { get; init; }

    public bool IsSaudiNational { get; init; }

    public bool IsGosiEligible { get; init; }

    public string WorkEmail { get; init; } = string.Empty;

    public string? PersonalEmail { get; init; }

    public string MobileNumber { get; init; } = string.Empty;

    public string DepartmentCode { get; init; } = string.Empty;

    public string DepartmentName { get; init; } = string.Empty;

    public string JobTitle { get; init; } = string.Empty;

    public string? WorkLocation { get; init; }

    public Guid? ManagerEmployeeId { get; init; }

    public Guid? DepartmentId { get; init; }

    public Guid? BranchId { get; init; }

    public Guid? JobTitleId { get; init; }

    public string BankName { get; init; } = string.Empty;

    public string Iban { get; init; } = string.Empty;
}
