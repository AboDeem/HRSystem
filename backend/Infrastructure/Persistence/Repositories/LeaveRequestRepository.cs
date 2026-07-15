using Microsoft.EntityFrameworkCore;
using SMIT.HR.Application.Abstractions.Persistence;
using SMIT.HR.Application.Common.Models;
using SMIT.HR.Application.Leave.Common;
using SMIT.HR.Domain.Leave;
using SMIT.HR.Domain.Leave.Enums;

namespace SMIT.HR.Infrastructure.Persistence.Repositories;

public sealed class LeaveRequestRepository : ILeaveRequestRepository
{
    private readonly HrDbContext _dbContext;

    public LeaveRequestRepository(HrDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task AddAsync(LeaveRequest request, CancellationToken cancellationToken)
    {
        return _dbContext.LeaveRequests.AddAsync(request, cancellationToken).AsTask();
    }

    public Task<bool> HasOverlappingRequestAsync(Guid employeeId, DateOnly startDate, DateOnly endDate, CancellationToken cancellationToken)
    {
        return _dbContext.LeaveRequests.AnyAsync(
            request => request.EmployeeId == employeeId
                       && request.Status != LeaveRequestStatus.Rejected
                       && request.Status != LeaveRequestStatus.Cancelled
                       && request.StartDate <= endDate
                       && startDate <= request.EndDate,
            cancellationToken);
    }

    public Task<LeaveRequest?> GetByIdReadOnlyAsync(Guid requestId, CancellationToken cancellationToken)
    {
        return _dbContext.LeaveRequests
            .AsNoTracking()
            .SingleOrDefaultAsync(request => request.Id == requestId, cancellationToken);
    }

    public async Task<PagedResult<LeaveRequest>> GetPagedAsync(LeaveRequestFilter filter, CancellationToken cancellationToken)
    {
        var query = _dbContext.LeaveRequests.AsNoTracking().AsQueryable();

        if (filter.EmployeeId.HasValue)
        {
            query = query.Where(request => request.EmployeeId == filter.EmployeeId.Value);
        }

        if (filter.LeaveTypeId.HasValue)
        {
            query = query.Where(request => request.LeaveTypeId == filter.LeaveTypeId.Value);
        }

        if (filter.Status.HasValue)
        {
            query = query.Where(request => request.Status == filter.Status.Value);
        }

        var totalCount = await query.CountAsync(cancellationToken);

        var requests = await query
            .OrderByDescending(request => request.StartDate)
            .ThenBy(request => request.EmployeeId)
            .Skip((filter.PageNumber - 1) * filter.PageSize)
            .Take(filter.PageSize)
            .ToListAsync(cancellationToken);

        return new PagedResult<LeaveRequest>(requests, totalCount, filter.PageNumber, filter.PageSize);
    }
}
