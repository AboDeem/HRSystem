using SMIT.HR.Domain.Employees.Enums;

namespace SMIT.HR.Application.Employees.Dtos;

public sealed record EmployeeListItemDto(
    Guid Id,
    string EmployeeNumber,
    string FullNameEnglish,
    string FullNameArabic,
    string DepartmentName,
    string JobTitle,
    string WorkEmail,
    string MobileNumber,
    EmploymentStatus Status,
    DateOnly HireDate);
