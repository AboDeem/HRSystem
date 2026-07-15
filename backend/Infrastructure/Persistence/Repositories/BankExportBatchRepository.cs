using Microsoft.EntityFrameworkCore;
using SMIT.HR.Application.Abstractions.Persistence;
using SMIT.HR.Application.Common.Models;
using SMIT.HR.Application.Payroll.Common;
using SMIT.HR.Domain.Payroll.BankExports;
using SMIT.HR.Domain.Payroll.Enums;

namespace SMIT.HR.Infrastructure.Persistence.Repositories;

public sealed class BankExportBatchRepository : IBankExportBatchRepository
{
    private readonly HrDbContext _dbContext;

    public BankExportBatchRepository(HrDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task AddAsync(BankExportBatch bankExportBatch, CancellationToken cancellationToken)
    {
        return _dbContext.BankExportBatches.AddAsync(bankExportBatch, cancellationToken).AsTask();
    }

    public Task<bool> ExistsByIdAsync(Guid bankExportBatchId, CancellationToken cancellationToken)
    {
        return _dbContext.BankExportBatches.AnyAsync(batch => batch.Id == bankExportBatchId, cancellationToken);
    }

    public Task<BankExportBatch?> GetByIdAsync(
        Guid bankExportBatchId,
        CancellationToken cancellationToken)
    {
        return _dbContext.BankExportBatches
            .AsSplitQuery()
            .Include(batch => batch.Lines)
            .SingleOrDefaultAsync(batch => batch.Id == bankExportBatchId, cancellationToken);
    }

    public Task<BankExportBatch?> GetByIdReadOnlyAsync(
        Guid bankExportBatchId,
        CancellationToken cancellationToken)
    {
        return _dbContext.BankExportBatches
            .AsNoTracking()
            .AsSplitQuery()
            .Include(batch => batch.Lines)
            .SingleOrDefaultAsync(batch => batch.Id == bankExportBatchId, cancellationToken);
    }

    public Task<BankExportBatch?> GetActiveByPayrollRunReadOnlyAsync(
        Guid payrollRunId,
        CancellationToken cancellationToken)
    {
        return _dbContext.BankExportBatches
            .AsNoTracking()
            .AsSplitQuery()
            .Include(batch => batch.Lines)
            .SingleOrDefaultAsync(
                batch => batch.PayrollRunId == payrollRunId
                    && batch.IsActive
                    && batch.Status != BankExportBatchStatus.Cancelled,
                cancellationToken);
    }

    public async Task<PagedResult<BankExportBatch>> GetPagedAsync(
        BankExportBatchFilter filter,
        CancellationToken cancellationToken)
    {
        var query = _dbContext.BankExportBatches
            .AsNoTracking()
            .AsQueryable();

        if (!filter.IncludeInactive)
        {
            query = query.Where(batch => batch.IsActive);
        }

        if (filter.PayrollRunId.HasValue)
        {
            query = query.Where(batch => batch.PayrollRunId == filter.PayrollRunId.Value);
        }

        if (filter.WpsFileId.HasValue)
        {
            query = query.Where(batch => batch.WpsFileId == filter.WpsFileId.Value);
        }

        if (filter.Status.HasValue)
        {
            query = query.Where(batch => batch.Status == filter.Status.Value);
        }

        var totalCount = await query.CountAsync(cancellationToken);

        var batches = await query
            .OrderByDescending(batch => batch.GeneratedAtUtc)
            .ThenBy(batch => batch.BatchNumber)
            .Skip((filter.PageNumber - 1) * filter.PageSize)
            .Take(filter.PageSize)
            .ToListAsync(cancellationToken);

        return new PagedResult<BankExportBatch>(batches, totalCount, filter.PageNumber, filter.PageSize);
    }

    public async Task<PagedResult<BankExportLine>> GetLinesAsync(
        Guid bankExportBatchId,
        BankExportLineFilter filter,
        CancellationToken cancellationToken)
    {
        var query = _dbContext.BankExportLines
            .AsNoTracking()
            .Where(line => line.BankExportBatchId == bankExportBatchId);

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

        return new PagedResult<BankExportLine>(lines, totalCount, filter.PageNumber, filter.PageSize);
    }
}
