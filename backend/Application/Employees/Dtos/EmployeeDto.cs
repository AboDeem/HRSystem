using SMIT.HR.Domain.Employees.Enums;

namespace SMIT.HR.Application.Employees.Dtos;

public sealed record EmployeeDto(
    Guid Id,
    string EmployeeNumber,
    string FullNameEnglish,
    string FullNameArabic,
    DocumentType DocumentType,
    string DocumentNumber,
    DateOnly DateOfBirth,
    DateOnly HireDate,
    DateOnly? TerminationDate,
    Gender Gender,
    bool IsSaudiNational,
    bool IsGosiEligible,
    string WorkEmail,
    string? PersonalEmail,
    string MobileNumber,
    string DepartmentCode,
    string DepartmentName,
    string JobTitle,
    string? WorkLocation,
    Guid? ManagerEmployeeId,
    Guid? DepartmentId,
    Guid? BranchId,
    Guid? JobTitleId,
    EmploymentStatus Status,
    string BankName,
    string Iban,
    DateTime CreatedAtUtc,
    DateTime? ModifiedAtUtc);
