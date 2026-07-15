using Microsoft.EntityFrameworkCore;
using SMIT.HR.Application.Abstractions.Persistence;
using SMIT.HR.Application.Common.Models;
using SMIT.HR.Application.Payroll.Common;
using SMIT.HR.Domain.Payroll.PayrollRuns;

namespace SMIT.HR.Infrastructure.Persistence.Repositories;

public sealed class PayrollRunRepository : IPayrollRunRepository
{
    private readonly HrDbContext _dbContext;

    public PayrollRunRepository(HrDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task AddAsync(PayrollRun run, CancellationToken cancellationToken)
    {
        return _dbContext.PayrollRuns.AddAsync(run, cancellationToken).AsTask();
    }

    public Task<bool> ExistsForPeriodGroupAsync(
        Guid payrollPeriodId,
        Guid? payrollGroupId,
        Guid? excludeRunId,
        CancellationToken cancellationToken)
    {
        return _dbContext.PayrollRuns.AnyAsync(
            run => run.PayrollPeriodId == payrollPeriodId
                   && run.PayrollGroupId == payrollGroupId
                   && (!excludeRunId.HasValue || run.Id != excludeRunId.Value),
            cancellationToken);
    }

    public Task<bool> ExistsByIdAsync(Guid runId, CancellationToken cancellationToken)
    {
        return _dbContext.PayrollRuns.AnyAsync(run => run.Id == runId, cancellationToken);
    }

    public Task<PayrollRun?> GetByIdAsync(Guid runId, CancellationToken cancellationToken)
    {
        return _dbContext.PayrollRuns
            .Include(run => run.Employees)
            .ThenInclude(employee => employee.Lines)
            .SingleOrDefaultAsync(run => run.Id == runId, cancellationToken);
    }

    public Task<PayrollRun?> GetByIdReadOnlyAsync(Guid runId, CancellationToken cancellationToken)
    {
        return _dbContext.PayrollRuns
            .AsNoTracking()
            .AsSplitQuery()
            .Include(run => run.Employees)
            .ThenInclude(employee => employee.Lines)
            .SingleOrDefaultAsync(run => run.Id == runId, cancellationToken);
    }

    public async Task<PagedResult<PayrollRun>> GetPagedAsync(PayrollRunFilter filter, CancellationToken cancellationToken)
    {
        var query = _dbContext.PayrollRuns
            .AsNoTracking()
            .AsSplitQuery()
            .Include(run => run.Employees)
            .ThenInclude(employee => employee.Lines)
            .AsQueryable();

        if (filter.PayrollPeriodId.HasValue)
        {
            query = query.Where(run => run.PayrollPeriodId == filter.PayrollPeriodId.Value);
        }

        if (filter.PayrollGroupId.HasValue)
        {
            query = query.Where(run => run.PayrollGroupId == filter.PayrollGroupId.Value);
        }

        if (filter.Status.HasValue)
        {
            query = query.Where(run => run.Status == filter.Status.Value);
        }

        var totalCount = await query.CountAsync(cancellationToken);

        var runs = await query
            .OrderByDescending(run => run.CreatedAtUtc)
            .Skip((filter.PageNumber - 1) * filter.PageSize)
            .Take(filter.PageSize)
            .ToListAsync(cancellationToken);

        return new PagedResult<PayrollRun>(runs, totalCount, filter.PageNumber, filter.PageSize);
    }

    public async Task<PagedResult<PayrollRunEmployee>> GetEmployeeResultsAsync(
        Guid runId,
        PayrollRunEmployeeFilter filter,
        CancellationToken cancellationToken)
    {
        var query = _dbContext.PayrollRunEmployees
            .AsNoTracking()
            .AsSplitQuery()
            .Include(employee => employee.Lines)
            .Where(employee => employee.PayrollRunId == runId);

        if (filter.EmployeeId.HasValue)
        {
            query = query.Where(employee => employee.EmployeeId == filter.EmployeeId.Value);
        }

        var totalCount = await query.CountAsync(cancellationToken);

        var employees = await query
            .OrderBy(employee => employee.EmployeeId)
            .Skip((filter.PageNumber - 1) * filter.PageSize)
            .Take(filter.PageSize)
            .ToListAsync(cancellationToken);

        return new PagedResult<PayrollRunEmployee>(employees, totalCount, filter.PageNumber, filter.PageSize);
    }

    public async Task<PagedResult<PayrollRunLine>> GetLineSnapshotsAsync(
        Guid runId,
        PayrollRunLineFilter filter,
        CancellationToken cancellationToken)
    {
        var query = _dbContext.PayrollRunLines
            .AsNoTracking()
            .Where(line => _dbContext.PayrollRunEmployees
                .Any(employee => employee.Id == line.PayrollRunEmployeeId
                                 && employee.PayrollRunId == runId
                                 && (!filter.EmployeeId.HasValue || employee.EmployeeId == filter.EmployeeId.Value)));

        var totalCount = await query.CountAsync(cancellationToken);

        var lines = await query
            .OrderBy(line => line.PayrollRunEmployeeId)
            .ThenBy(line => line.ComponentCode)
            .Skip((filter.PageNumber - 1) * filter.PageSize)
            .Take(filter.PageSize)
            .ToListAsync(cancellationToken);

        return new PagedResult<PayrollRunLine>(lines, totalCount, filter.PageNumber, filter.PageSize);
    }

    public void MarkCalculationResultsAsAdded(PayrollRun run)
    {
        foreach (var employee in run.Employees)
        {
            _dbContext.Entry(employee).State = EntityState.Added;

            foreach (var line in employee.Lines)
            {
                _dbContext.Entry(line).State = EntityState.Added;
            }
        }
    }
}
