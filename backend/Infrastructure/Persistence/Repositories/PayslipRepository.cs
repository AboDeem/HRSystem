using Microsoft.EntityFrameworkCore;
using SMIT.HR.Application.Abstractions.Persistence;
using SMIT.HR.Application.Common.Models;
using SMIT.HR.Application.Payroll.Common;
using SMIT.HR.Domain.Payroll.Payslips;

namespace SMIT.HR.Infrastructure.Persistence.Repositories;

public sealed class PayslipRepository : IPayslipRepository
{
    private readonly HrDbContext _dbContext;

    public PayslipRepository(HrDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task AddRangeAsync(IEnumerable<Payslip> payslips, CancellationToken cancellationToken)
    {
        return _dbContext.Payslips.AddRangeAsync(payslips, cancellationToken);
    }

    public Task<Payslip?> GetByIdReadOnlyAsync(Guid payslipId, CancellationToken cancellationToken)
    {
        return _dbContext.Payslips
            .AsNoTracking()
            .AsSplitQuery()
            .Include(payslip => payslip.Lines)
            .SingleOrDefaultAsync(payslip => payslip.Id == payslipId, cancellationToken);
    }

    public async Task<IReadOnlyCollection<Payslip>> GetByPayrollRunReadOnlyAsync(
        Guid payrollRunId,
        CancellationToken cancellationToken)
    {
        return await _dbContext.Payslips
            .AsNoTracking()
            .AsSplitQuery()
            .Include(payslip => payslip.Lines)
            .Where(payslip => payslip.PayrollRunId == payrollRunId)
            .OrderBy(payslip => payslip.EmployeeNumber)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyCollection<Guid>> GetExistingPayrollRunEmployeeIdsAsync(
        Guid payrollRunId,
        CancellationToken cancellationToken)
    {
        return await _dbContext.Payslips
            .AsNoTracking()
            .Where(payslip => payslip.PayrollRunId == payrollRunId)
            .Select(payslip => payslip.PayrollRunEmployeeId)
            .ToListAsync(cancellationToken);
    }

    public async Task<PagedResult<Payslip>> GetPagedAsync(
        PayslipFilter filter,
        CancellationToken cancellationToken)
    {
        var query = _dbContext.Payslips
            .AsNoTracking()
            .AsSplitQuery()
            .Include(payslip => payslip.Lines)
            .AsQueryable();

        if (filter.PayrollRunId.HasValue)
        {
            query = query.Where(payslip => payslip.PayrollRunId == filter.PayrollRunId.Value);
        }

        if (filter.EmployeeId.HasValue)
        {
            query = query.Where(payslip => payslip.EmployeeId == filter.EmployeeId.Value);
        }

        var totalCount = await query.CountAsync(cancellationToken);

        var payslips = await query
            .OrderByDescending(payslip => payslip.GeneratedAtUtc)
            .ThenBy(payslip => payslip.EmployeeNumber)
            .Skip((filter.PageNumber - 1) * filter.PageSize)
            .Take(filter.PageSize)
            .ToListAsync(cancellationToken);

        return new PagedResult<Payslip>(payslips, totalCount, filter.PageNumber, filter.PageSize);
    }
}
