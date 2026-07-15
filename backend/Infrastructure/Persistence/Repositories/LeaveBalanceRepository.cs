using Microsoft.EntityFrameworkCore;
using SMIT.HR.Application.Abstractions.Persistence;
using SMIT.HR.Application.Common.Models;
using SMIT.HR.Application.Leave.Common;
using SMIT.HR.Domain.Leave;

namespace SMIT.HR.Infrastructure.Persistence.Repositories;

public sealed class LeaveBalanceRepository : ILeaveBalanceRepository
{
    private readonly HrDbContext _dbContext;

    public LeaveBalanceRepository(HrDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task AddAsync(LeaveBalance balance, CancellationToken cancellationToken)
    {
        return _dbContext.LeaveBalances.AddAsync(balance, cancellationToken).AsTask();
    }

    public Task<bool> ExistsAsync(Guid employeeId, Guid leaveTypeId, int year, Guid? excludeBalanceId, CancellationToken cancellationToken)
    {
        return _dbContext.LeaveBalances.AnyAsync(
            balance => balance.EmployeeId == employeeId
                       && balance.LeaveTypeId == leaveTypeId
                       && balance.Year == year
                       && (!excludeBalanceId.HasValue || balance.Id != excludeBalanceId.Value),
            cancellationToken);
    }

    public Task<LeaveBalance?> GetByIdReadOnlyAsync(Guid balanceId, CancellationToken cancellationToken)
    {
        return _dbContext.LeaveBalances
            .AsNoTracking()
            .SingleOrDefaultAsync(balance => balance.Id == balanceId, cancellationToken);
    }

    public Task<LeaveBalance?> GetByEmployeeTypeYearReadOnlyAsync(Guid employeeId, Guid leaveTypeId, int year, CancellationToken cancellationToken)
    {
        return _dbContext.LeaveBalances
            .AsNoTracking()
            .SingleOrDefaultAsync(
                balance => balance.EmployeeId == employeeId
                           && balance.LeaveTypeId == leaveTypeId
                           && balance.Year == year,
                cancellationToken);
    }

    public async Task<PagedResult<LeaveBalance>> GetPagedAsync(LeaveBalanceFilter filter, CancellationToken cancellationToken)
    {
        var query = _dbContext.LeaveBalances.AsNoTracking().AsQueryable();

        if (filter.EmployeeId.HasValue)
        {
            query = query.Where(balance => balance.EmployeeId == filter.EmployeeId.Value);
        }

        if (filter.LeaveTypeId.HasValue)
        {
            query = query.Where(balance => balance.LeaveTypeId == filter.LeaveTypeId.Value);
        }

        if (filter.Year.HasValue)
        {
            query = query.Where(balance => balance.Year == filter.Year.Value);
        }

        var totalCount = await query.CountAsync(cancellationToken);

        var balances = await query
            .OrderByDescending(balance => balance.Year)
            .ThenBy(balance => balance.EmployeeId)
            .Skip((filter.PageNumber - 1) * filter.PageSize)
            .Take(filter.PageSize)
            .ToListAsync(cancellationToken);

        return new PagedResult<LeaveBalance>(balances, totalCount, filter.PageNumber, filter.PageSize);
    }
}
