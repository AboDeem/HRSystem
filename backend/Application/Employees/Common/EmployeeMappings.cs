using SMIT.HR.Application.Common.Models;
using SMIT.HR.Application.Employees.Dtos;
using SMIT.HR.Domain.Employees;

namespace SMIT.HR.Application.Employees.Common;

internal static class EmployeeMappings
{
    public static EmployeeDto ToDto(this Employee employee)
    {
        return new EmployeeDto(
            employee.Id,
            employee.EmployeeNumber,
            employee.FullName.English,
            employee.FullName.Arabic,
            employee.IdentityDocument.DocumentType,
            employee.IdentityDocument.Number,
            employee.DateOfBirth,
            employee.HireDate,
            employee.TerminationDate,
            employee.Gender,
            employee.IsSaudiNational,
            employee.IsGosiEligible,
            employee.WorkEmail,
            employee.PersonalEmail,
            employee.MobileNumber,
            employee.DepartmentCode,
            employee.DepartmentName,
            employee.JobTitle,
            employee.WorkLocation,
            employee.ManagerEmployeeId,
            employee.DepartmentId,
            employee.BranchId,
            employee.JobTitleId,
            employee.Status,
            employee.BankAccount.BankName,
            employee.BankAccount.Iban,
            employee.CreatedAtUtc,
            employee.ModifiedAtUtc);
    }

    public static EmployeeListItemDto ToListItemDto(this Employee employee)
    {
        return new EmployeeListItemDto(
            employee.Id,
            employee.EmployeeNumber,
            employee.FullName.English,
            employee.FullName.Arabic,
            employee.DepartmentName,
            employee.JobTitle,
            employee.WorkEmail,
            employee.MobileNumber,
            employee.Status,
            employee.HireDate);
    }

    public static PagedResult<EmployeeListItemDto> ToListItemResult(this PagedResult<Employee> pagedEmployees)
    {
        return new PagedResult<EmployeeListItemDto>(
            pagedEmployees.Items.Select(ToListItemDto).ToArray(),
            pagedEmployees.TotalCount,
            pagedEmployees.PageNumber,
            pagedEmployees.PageSize);
    }
}
