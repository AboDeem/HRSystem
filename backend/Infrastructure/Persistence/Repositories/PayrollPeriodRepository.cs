using Microsoft.EntityFrameworkCore;
using SMIT.HR.Application.Abstractions.Persistence;
using SMIT.HR.Application.Common.Models;
using SMIT.HR.Application.Payroll.Common;
using SMIT.HR.Domain.Payroll.PayrollRuns;

namespace SMIT.HR.Infrastructure.Persistence.Repositories;

public sealed class PayrollPeriodRepository : IPayrollPeriodRepository
{
    private readonly HrDbContext _dbContext;

    public PayrollPeriodRepository(HrDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task AddAsync(PayrollPeriod period, CancellationToken cancellationToken)
    {
        return _dbContext.PayrollPeriods.AddAsync(period, cancellationToken).AsTask();
    }

    public Task<bool> ExistsByCodeAsync(string code, Guid? excludePeriodId, CancellationToken cancellationToken)
    {
        var normalizedCode = NormalizeCode(code);

        return _dbContext.PayrollPeriods.AnyAsync(
            period => period.Code == normalizedCode
                      && (!excludePeriodId.HasValue || period.Id != excludePeriodId.Value),
            cancellationToken);
    }

    public Task<PayrollPeriod?> GetByIdReadOnlyAsync(Guid periodId, CancellationToken cancellationToken)
    {
        return _dbContext.PayrollPeriods
            .AsNoTracking()
            .SingleOrDefaultAsync(period => period.Id == periodId, cancellationToken);
    }

    public async Task<PagedResult<PayrollPeriod>> GetPagedAsync(PayrollPeriodFilter filter, CancellationToken cancellationToken)
    {
        var query = _dbContext.PayrollPeriods.AsNoTracking().AsQueryable();

        if (filter.Status.HasValue)
        {
            query = query.Where(period => period.Status == filter.Status.Value);
        }

        if (!string.IsNullOrWhiteSpace(filter.Search))
        {
            var searchTerm = filter.Search.Trim();
            query = query.Where(period => period.Code.Contains(searchTerm) || period.Name.Contains(searchTerm));
        }

        var totalCount = await query.CountAsync(cancellationToken);

        var periods = await query
            .OrderByDescending(period => period.StartDate)
            .ThenBy(period => period.Code)
            .Skip((filter.PageNumber - 1) * filter.PageSize)
            .Take(filter.PageSize)
            .ToListAsync(cancellationToken);

        return new PagedResult<PayrollPeriod>(periods, totalCount, filter.PageNumber, filter.PageSize);
    }

    private static string NormalizeCode(string value)
    {
        return value.Trim().ToUpperInvariant();
    }
}
