using Microsoft.EntityFrameworkCore;
using SMIT.HR.Application.Abstractions.Persistence;
using SMIT.HR.Application.Common.Models;
using SMIT.HR.Application.Organization.Common;
using SMIT.HR.Domain.Organization;

namespace SMIT.HR.Infrastructure.Persistence.Repositories;

public sealed class DepartmentRepository : IDepartmentRepository
{
    private readonly HrDbContext _dbContext;

    public DepartmentRepository(HrDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task AddAsync(Department department, CancellationToken cancellationToken)
    {
        return _dbContext.Departments.AddAsync(department, cancellationToken).AsTask();
    }

    public Task<bool> ExistsByCodeAsync(string code, Guid? excludeDepartmentId, CancellationToken cancellationToken)
    {
        var normalizedCode = NormalizeCode(code);

        return _dbContext.Departments.AnyAsync(
            department => department.Code == normalizedCode
                          && (!excludeDepartmentId.HasValue || department.Id != excludeDepartmentId.Value),
            cancellationToken);
    }

    public Task<Department?> GetByIdAsync(Guid departmentId, CancellationToken cancellationToken)
    {
        return _dbContext.Departments.SingleOrDefaultAsync(department => department.Id == departmentId, cancellationToken);
    }

    public Task<Department?> GetByIdReadOnlyAsync(Guid departmentId, CancellationToken cancellationToken)
    {
        return _dbContext.Departments
            .AsNoTracking()
            .SingleOrDefaultAsync(department => department.Id == departmentId, cancellationToken);
    }

    public async Task<PagedResult<Department>> GetPagedAsync(
        OrganizationFilter filter,
        CancellationToken cancellationToken)
    {
        var query = _dbContext.Departments.AsNoTracking().AsQueryable();

        if (!filter.IncludeInactive)
        {
            query = query.Where(department => department.IsActive);
        }

        if (!string.IsNullOrWhiteSpace(filter.Search))
        {
            var searchTerm = filter.Search.Trim();
            query = query.Where(department =>
                department.Code.Contains(searchTerm)
                || department.NameEnglish.Contains(searchTerm)
                || department.NameArabic.Contains(searchTerm));
        }

        var totalCount = await query.CountAsync(cancellationToken);

        var departments = await query
            .OrderBy(department => department.Code)
            .Skip((filter.PageNumber - 1) * filter.PageSize)
            .Take(filter.PageSize)
            .ToListAsync(cancellationToken);

        return new PagedResult<Department>(departments, totalCount, filter.PageNumber, filter.PageSize);
    }

    private static string NormalizeCode(string value)
    {
        return value.Trim().ToUpperInvariant();
    }
}
