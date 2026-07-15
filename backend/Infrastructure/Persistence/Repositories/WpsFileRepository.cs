using Microsoft.EntityFrameworkCore;
using SMIT.HR.Application.Abstractions.Persistence;
using SMIT.HR.Application.Common.Models;
using SMIT.HR.Application.Payroll.Common;
using SMIT.HR.Domain.Payroll.Enums;
using SMIT.HR.Domain.Payroll.Wps;

namespace SMIT.HR.Infrastructure.Persistence.Repositories;

public sealed class WpsFileRepository : IWpsFileRepository
{
    private readonly HrDbContext _dbContext;

    public WpsFileRepository(HrDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task AddAsync(WpsFile wpsFile, CancellationToken cancellationToken)
    {
        return _dbContext.WpsFiles.AddAsync(wpsFile, cancellationToken).AsTask();
    }

    public Task<bool> ExistsByIdAsync(Guid wpsFileId, CancellationToken cancellationToken)
    {
        return _dbContext.WpsFiles.AnyAsync(file => file.Id == wpsFileId, cancellationToken);
    }

    public Task<WpsFile?> GetByIdAsync(Guid wpsFileId, CancellationToken cancellationToken)
    {
        return _dbContext.WpsFiles
            .AsSplitQuery()
            .Include(file => file.Lines)
            .SingleOrDefaultAsync(file => file.Id == wpsFileId, cancellationToken);
    }

    public Task<WpsFile?> GetByIdReadOnlyAsync(Guid wpsFileId, CancellationToken cancellationToken)
    {
        return _dbContext.WpsFiles
            .AsNoTracking()
            .AsSplitQuery()
            .Include(file => file.Lines)
            .SingleOrDefaultAsync(file => file.Id == wpsFileId, cancellationToken);
    }

    public Task<WpsFile?> GetActiveByPayrollRunReadOnlyAsync(
        Guid payrollRunId,
        CancellationToken cancellationToken)
    {
        return _dbContext.WpsFiles
            .AsNoTracking()
            .AsSplitQuery()
            .Include(file => file.Lines)
            .SingleOrDefaultAsync(
                file => file.PayrollRunId == payrollRunId
                    && file.IsActive
                    && file.Status != WpsFileStatus.Cancelled,
                cancellationToken);
    }

    public async Task<PagedResult<WpsFile>> GetPagedAsync(
        WpsFileFilter filter,
        CancellationToken cancellationToken)
    {
        var query = _dbContext.WpsFiles
            .AsNoTracking()
            .AsQueryable();

        if (!filter.IncludeInactive)
        {
            query = query.Where(file => file.IsActive);
        }

        if (filter.PayrollRunId.HasValue)
        {
            query = query.Where(file => file.PayrollRunId == filter.PayrollRunId.Value);
        }

        if (filter.Status.HasValue)
        {
            query = query.Where(file => file.Status == filter.Status.Value);
        }

        var totalCount = await query.CountAsync(cancellationToken);

        var files = await query
            .OrderByDescending(file => file.GeneratedAtUtc)
            .ThenBy(file => file.BatchNumber)
            .Skip((filter.PageNumber - 1) * filter.PageSize)
            .Take(filter.PageSize)
            .ToListAsync(cancellationToken);

        return new PagedResult<WpsFile>(files, totalCount, filter.PageNumber, filter.PageSize);
    }

    public async Task<PagedResult<WpsFileLine>> GetLinesAsync(
        Guid wpsFileId,
        WpsFileLineFilter filter,
        CancellationToken cancellationToken)
    {
        var query = _dbContext.WpsFileLines
            .AsNoTracking()
            .Where(line => line.WpsFileId == wpsFileId);

        if (filter.EmployeeId.HasValue)
        {
            query = query.Where(line => line.EmployeeId == filter.EmployeeId.Value);
        }

        var totalCount = await query.CountAsync(cancellationToken);

        var lines = await query
            .OrderBy(line => line.EmployeeNumber)
            .Skip((filter.PageNumber - 1) * filter.PageSize)
            .Take(filter.PageSize)
            .ToListAsync(cancellationToken);

        return new PagedResult<WpsFileLine>(lines, totalCount, filter.PageNumber, filter.PageSize);
    }
}
