using Microsoft.EntityFrameworkCore;
using SMIT.HR.Application.Abstractions.Persistence;
using SMIT.HR.Application.Common.Models;
using SMIT.HR.Application.Payroll.Common;
using SMIT.HR.Domain.Payroll;

namespace SMIT.HR.Infrastructure.Persistence.Repositories;

public sealed class EmployeeSalaryPackageRepository : IEmployeeSalaryPackageRepository
{
    private readonly HrDbContext _dbContext;

    public EmployeeSalaryPackageRepository(HrDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task AddAsync(EmployeeSalaryPackage package, CancellationToken cancellationToken)
    {
        return _dbContext.EmployeeSalaryPackages.AddAsync(package, cancellationToken).AsTask();
    }

    public Task<bool> HasActiveOverlapAsync(
        Guid employeeId,
        DateOnly effectiveFrom,
        DateOnly? effectiveTo,
        Guid? excludePackageId,
        CancellationToken cancellationToken)
    {
        return _dbContext.EmployeeSalaryPackages
            .AsNoTracking()
            .AnyAsync(
                package => package.EmployeeId == employeeId
                           && package.IsActive
                           && (!excludePackageId.HasValue || package.Id != excludePackageId.Value)
                           && (!effectiveTo.HasValue || package.EffectiveFrom <= effectiveTo.Value)
                           && (!package.EffectiveTo.HasValue || package.EffectiveTo.Value >= effectiveFrom),
                cancellationToken);
    }

    public Task<EmployeeSalaryPackage?> GetByIdAsync(Guid packageId, CancellationToken cancellationToken)
    {
        return _dbContext.EmployeeSalaryPackages
            .Include(package => package.Components)
            .SingleOrDefaultAsync(package => package.Id == packageId, cancellationToken);
    }

    public Task<EmployeeSalaryPackage?> GetByIdReadOnlyAsync(Guid packageId, CancellationToken cancellationToken)
    {
        return _dbContext.EmployeeSalaryPackages
            .AsNoTracking()
            .Include(package => package.Components)
            .SingleOrDefaultAsync(package => package.Id == packageId, cancellationToken);
    }

    public Task<bool> HasActivePackagesUsingPayrollGroupAsync(Guid payrollGroupId, CancellationToken cancellationToken)
    {
        return _dbContext.EmployeeSalaryPackages
            .AsNoTracking()
            .AnyAsync(package => package.IsActive && package.PayrollGroupId == payrollGroupId, cancellationToken);
    }

    public Task<bool> HasActivePackagesUsingSalaryComponentAsync(Guid salaryComponentId, CancellationToken cancellationToken)
    {
        return _dbContext.EmployeeSalaryPackages
            .AsNoTracking()
            .Where(package => package.IsActive)
            .AnyAsync(package => package.Components.Any(component => component.SalaryComponentId == salaryComponentId), cancellationToken);
    }

    public async Task<PagedResult<EmployeeSalaryPackage>> GetPagedAsync(
        EmployeeSalaryPackageFilter filter,
        CancellationToken cancellationToken)
    {
        var query = _dbContext.EmployeeSalaryPackages
            .AsNoTracking()
            .Include(package => package.Components)
            .AsQueryable();

        if (!filter.IncludeInactive)
        {
            query = query.Where(package => package.IsActive);
        }

        if (filter.EmployeeId.HasValue)
        {
            query = query.Where(package => package.EmployeeId == filter.EmployeeId.Value);
        }

        if (filter.PayrollGroupId.HasValue)
        {
            query = query.Where(package => package.PayrollGroupId == filter.PayrollGroupId.Value);
        }

        var totalCount = await query.CountAsync(cancellationToken);

        var packages = await query
            .OrderByDescending(package => package.EffectiveFrom)
            .ThenBy(package => package.EmployeeId)
            .Skip((filter.PageNumber - 1) * filter.PageSize)
            .Take(filter.PageSize)
            .ToListAsync(cancellationToken);

        return new PagedResult<EmployeeSalaryPackage>(packages, totalCount, filter.PageNumber, filter.PageSize);
    }
}
