using Microsoft.EntityFrameworkCore;
using SMIT.HR.Application.Abstractions.Persistence;
using SMIT.HR.Application.Common.Models;
using SMIT.HR.Application.Payroll.Common;
using SMIT.HR.Domain.Payroll;

namespace SMIT.HR.Infrastructure.Persistence.Repositories;

public sealed class SalaryComponentRepository : ISalaryComponentRepository
{
    private readonly HrDbContext _dbContext;

    public SalaryComponentRepository(HrDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task AddAsync(SalaryComponent component, CancellationToken cancellationToken)
    {
        return _dbContext.SalaryComponents.AddAsync(component, cancellationToken).AsTask();
    }

    public Task<bool> ExistsByCodeAsync(string code, Guid? excludeComponentId, CancellationToken cancellationToken)
    {
        var normalizedCode = Normalize(code);

        return _dbContext.SalaryComponents.AnyAsync(
            component => component.Code == normalizedCode
                         && (!excludeComponentId.HasValue || component.Id != excludeComponentId.Value),
            cancellationToken);
    }

    public Task<SalaryComponent?> GetByIdAsync(Guid componentId, CancellationToken cancellationToken)
    {
        return _dbContext.SalaryComponents.SingleOrDefaultAsync(
            component => component.Id == componentId,
            cancellationToken);
    }

    public Task<SalaryComponent?> GetByIdReadOnlyAsync(Guid componentId, CancellationToken cancellationToken)
    {
        return _dbContext.SalaryComponents
            .AsNoTracking()
            .SingleOrDefaultAsync(component => component.Id == componentId, cancellationToken);
    }

    public async Task<PagedResult<SalaryComponent>> GetPagedAsync(
        SalaryComponentFilter filter,
        CancellationToken cancellationToken)
    {
        var query = _dbContext.SalaryComponents.AsNoTracking().AsQueryable();

        if (!filter.IncludeInactive)
        {
            query = query.Where(component => component.IsActive);
        }

        if (!string.IsNullOrWhiteSpace(filter.Search))
        {
            var searchTerm = filter.Search.Trim();
            query = query.Where(component =>
                component.Code.Contains(searchTerm)
                || component.NameEnglish.Contains(searchTerm)
                || component.NameArabic.Contains(searchTerm));
        }

        if (filter.Type.HasValue)
        {
            query = query.Where(component => component.Type == filter.Type.Value);
        }

        if (filter.Category.HasValue)
        {
            query = query.Where(component => component.Category == filter.Category.Value);
        }

        var totalCount = await query.CountAsync(cancellationToken);

        var components = await query
            .OrderBy(component => component.Code)
            .Skip((filter.PageNumber - 1) * filter.PageSize)
            .Take(filter.PageSize)
            .ToListAsync(cancellationToken);

        return new PagedResult<SalaryComponent>(components, totalCount, filter.PageNumber, filter.PageSize);
    }

    private static string Normalize(string value)
    {
        return value.Trim().ToUpperInvariant();
    }
}
