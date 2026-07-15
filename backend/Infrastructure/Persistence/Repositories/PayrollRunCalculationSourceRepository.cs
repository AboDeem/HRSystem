using Microsoft.EntityFrameworkCore;
using SMIT.HR.Application.Abstractions.Persistence;
using SMIT.HR.Application.Common.Exceptions;
using SMIT.HR.Application.Payroll.Common;

namespace SMIT.HR.Infrastructure.Persistence.Repositories;

public sealed class PayrollRunCalculationSourceRepository : IPayrollRunCalculationSourceRepository
{
    private readonly HrDbContext _dbContext;

    public PayrollRunCalculationSourceRepository(HrDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<IReadOnlyCollection<PayrollRunCalculationSource>> GetSourcesAsync(
        DateOnly periodStartDate,
        DateOnly periodEndDate,
        Guid? payrollGroupId,
        CancellationToken cancellationToken)
    {
        var packages = await _dbContext.EmployeeSalaryPackages
            .AsNoTracking()
            .Include(package => package.Components)
            .Where(package => package.IsActive
                              && package.EffectiveFrom <= periodEndDate
                              && (!package.EffectiveTo.HasValue || package.EffectiveTo.Value >= periodStartDate)
                              && (!payrollGroupId.HasValue || package.PayrollGroupId == payrollGroupId.Value))
            .ToListAsync(cancellationToken);

        if (packages.Count == 0)
        {
            return Array.Empty<PayrollRunCalculationSource>();
        }

        var salaryComponentIds = packages
            .SelectMany(package => package.Components)
            .Select(component => component.SalaryComponentId)
            .Distinct()
            .ToArray();

        var salaryComponents = await _dbContext.SalaryComponents
            .AsNoTracking()
            .Where(component => salaryComponentIds.Contains(component.Id))
            .ToDictionaryAsync(component => component.Id, cancellationToken);

        var employeeIds = packages
            .Select(package => package.EmployeeId)
            .Distinct()
            .ToArray();

        var employees = await _dbContext.Employees
            .AsNoTracking()
            .Where(employee => employeeIds.Contains(employee.Id))
            .ToDictionaryAsync(employee => employee.Id, cancellationToken);

        var payrollGroupIds = packages
            .Select(package => package.PayrollGroupId)
            .Distinct()
            .ToArray();

        var payrollGroups = await _dbContext.PayrollGroups
            .AsNoTracking()
            .Where(group => payrollGroupIds.Contains(group.Id))
            .ToDictionaryAsync(group => group.Id, cancellationToken);

        var contracts = await _dbContext.EmploymentContracts
            .AsNoTracking()
            .Where(contract => employeeIds.Contains(contract.EmployeeId)
                               && contract.IsActive
                               && contract.StartDate <= periodEndDate
                               && (!contract.EndDate.HasValue || contract.EndDate.Value >= periodStartDate))
            .ToListAsync(cancellationToken);

        var contractLookup = contracts
            .GroupBy(contract => contract.EmployeeId)
            .ToDictionary(
                group => group.Key,
                group => group.OrderByDescending(contract => contract.StartDate).ToArray());

        return packages
            .Select(package =>
            {
                if (!employees.TryGetValue(package.EmployeeId, out var employee))
                {
                    throw new InvalidOperationException($"Employee '{package.EmployeeId}' was not found.");
                }

                if (!payrollGroups.TryGetValue(package.PayrollGroupId, out var payrollGroup))
                {
                    throw new InvalidOperationException($"Payroll group '{package.PayrollGroupId}' was not found.");
                }

                contractLookup.TryGetValue(package.EmployeeId, out var employeeContracts);
                employeeContracts ??= Array.Empty<SMIT.HR.Domain.EmploymentContracts.EmploymentContract>();
                var activeContract = employeeContracts.FirstOrDefault();

                var lines = package.Components
                    .Select(component =>
                    {
                        if (!salaryComponents.TryGetValue(component.SalaryComponentId, out var salaryComponent))
                        {
                            throw new ConflictException(
                                $"Salary component '{component.SalaryComponentId}' referenced by salary package '{package.Id}' was not found.");
                        }

                        return new PayrollRunCalculationLineSource(
                            salaryComponent.Id,
                            salaryComponent.Code,
                            salaryComponent.NameEnglish,
                            salaryComponent.NameArabic,
                            salaryComponent.Type,
                            salaryComponent.Category,
                            salaryComponent.IsActive,
                            component.Amount);
                    })
                    .ToArray();

                return new PayrollRunCalculationSource(
                    package.EmployeeId,
                    employee.EmployeeNumber,
                    employee.FullName.English,
                    employee.FullName.Arabic,
                    package.PayrollGroupId,
                    payrollGroup.Code,
                    payrollGroup.NameEnglish,
                    payrollGroup.NameArabic,
                    package.Id,
                    activeContract?.Id,
                    activeContract?.ContractNumber,
                    activeContract?.ContractType,
                    activeContract?.BasicSalary,
                    activeContract?.HousingAllowance,
                    activeContract?.TransportationAllowance,
                    employee.IsSaudiNational,
                    employee.IsGosiEligible,
                    employeeContracts.Length,
                    package.EffectiveFrom,
                    package.EffectiveTo,
                    lines);
            })
            .ToArray();
    }
}
