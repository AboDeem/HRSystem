using SMIT.HR.Application.Common.Models;
using SMIT.HR.Application.Payroll.Common;
using SMIT.HR.Domain.Payroll;

namespace SMIT.HR.Application.Abstractions.Persistence;

public interface IEmployeeSalaryPackageRepository
{
    Task AddAsync(EmployeeSalaryPackage package, CancellationToken cancellationToken);

    Task<bool> HasActiveOverlapAsync(
        Guid employeeId,
        DateOnly effectiveFrom,
        DateOnly? effectiveTo,
        Guid? excludePackageId,
        CancellationToken cancellationToken);

    Task<EmployeeSalaryPackage?> GetByIdAsync(Guid packageId, CancellationToken cancellationToken);

    Task<EmployeeSalaryPackage?> GetByIdReadOnlyAsync(Guid packageId, CancellationToken cancellationToken);

    Task<bool> HasActivePackagesUsingPayrollGroupAsync(Guid payrollGroupId, CancellationToken cancellationToken);

    Task<bool> HasActivePackagesUsingSalaryComponentAsync(Guid salaryComponentId, CancellationToken cancellationToken);

    Task<PagedResult<EmployeeSalaryPackage>> GetPagedAsync(
        EmployeeSalaryPackageFilter filter,
        CancellationToken cancellationToken);
}
