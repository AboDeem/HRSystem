using Microsoft.EntityFrameworkCore;
using SMIT.HR.Application.Abstractions.Persistence;
using SMIT.HR.Application.Common.Models;
using SMIT.HR.Application.Payroll.Common;
using SMIT.HR.Domain.Payroll;

namespace SMIT.HR.Infrastructure.Persistence.Repositories;

public sealed class PayrollGroupRepository : IPayrollGroupRepository
{
    private readonly HrDbContext _dbContext;

    public PayrollGroupRepository(HrDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task AddAsync(PayrollGroup group, CancellationToken cancellationToken)
    {
        return _dbContext.PayrollGroups.AddAsync(group, cancellationToken).AsTask();
    }

    public Task<bool> ExistsByCodeAsync(string code, Guid? excludeGroupId, CancellationToken cancellationToken)
    {
        var normalizedCode = Normalize(code);

        return _dbContext.PayrollGroups.AnyAsync(
            group => group.Code == normalizedCode
                     && (!excludeGroupId.HasValue || group.Id != excludeGroupId.Value),
            cancellationToken);
    }

    public Task<PayrollGroup?> GetByIdAsync(Guid groupId, CancellationToken cancellationToken)
    {
        return _dbContext.PayrollGroups.SingleOrDefaultAsync(group => group.Id == groupId, cancellationToken);
    }

    public Task<PayrollGroup?> GetByIdReadOnlyAsync(Guid groupId, CancellationToken cancellationToken)
    {
        return _dbContext.PayrollGroups
            .AsNoTracking()
            .SingleOrDefaultAsync(group => group.Id == groupId, cancellationToken);
    }

    public async Task<PagedResult<PayrollGroup>> GetPagedAsync(
        PayrollGroupFilter filter,
        CancellationToken cancellationToken)
    {
        var query = _dbContext.PayrollGroups.AsNoTracking().AsQueryable();

        if (!filter.IncludeInactive)
        {
            query = query.Where(group => group.IsActive);
        }

        if (!string.IsNullOrWhiteSpace(filter.Search))
        {
            var searchTerm = filter.Search.Trim();
            query = query.Where(group =>
                group.Code.Contains(searchTerm)
                || group.NameEnglish.Contains(searchTerm)
                || group.NameArabic.Contains(searchTerm));
        }

        var totalCount = await query.CountAsync(cancellationToken);

        var groups = await query
            .OrderBy(group => group.Code)
            .Skip((filter.PageNumber - 1) * filter.PageSize)
            .Take(filter.PageSize)
            .ToListAsync(cancellationToken);

        return new PagedResult<PayrollGroup>(groups, totalCount, filter.PageNumber, filter.PageSize);
    }

    private static string Normalize(string value)
    {
        return value.Trim().ToUpperInvariant();
    }
}
