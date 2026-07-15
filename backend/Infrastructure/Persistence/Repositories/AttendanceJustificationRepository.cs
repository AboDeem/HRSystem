using Microsoft.EntityFrameworkCore;
using SMIT.HR.Application.Abstractions.Persistence;
using SMIT.HR.Application.Attendance.Common;
using SMIT.HR.Application.Common.Models;
using SMIT.HR.Domain.Attendance;

namespace SMIT.HR.Infrastructure.Persistence.Repositories;

public sealed class AttendanceJustificationRepository : IAttendanceJustificationRepository
{
    private readonly HrDbContext _dbContext;

    public AttendanceJustificationRepository(HrDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task AddAsync(AttendanceJustification justification, CancellationToken cancellationToken)
    {
        return _dbContext.AttendanceJustifications.AddAsync(justification, cancellationToken).AsTask();
    }

    public Task<AttendanceJustification?> GetByIdReadOnlyAsync(
        Guid justificationId,
        CancellationToken cancellationToken)
    {
        return _dbContext.AttendanceJustifications
            .AsNoTracking()
            .SingleOrDefaultAsync(justification => justification.Id == justificationId, cancellationToken);
    }

    public async Task<PagedResult<AttendanceJustification>> GetPagedAsync(
        AttendanceJustificationFilter filter,
        CancellationToken cancellationToken)
    {
        var query = _dbContext.AttendanceJustifications.AsNoTracking().AsQueryable();

        if (filter.EmployeeId.HasValue)
        {
            query = query.Where(justification => justification.EmployeeId == filter.EmployeeId.Value);
        }

        if (filter.WorkDateFrom.HasValue)
        {
            query = query.Where(justification => justification.WorkDate >= filter.WorkDateFrom.Value);
        }

        if (filter.WorkDateTo.HasValue)
        {
            query = query.Where(justification => justification.WorkDate <= filter.WorkDateTo.Value);
        }

        var totalCount = await query.CountAsync(cancellationToken);

        var justifications = await query
            .OrderByDescending(justification => justification.WorkDate)
            .ThenBy(justification => justification.EmployeeId)
            .Skip((filter.PageNumber - 1) * filter.PageSize)
            .Take(filter.PageSize)
            .ToListAsync(cancellationToken);

        return new PagedResult<AttendanceJustification>(
            justifications,
            totalCount,
            filter.PageNumber,
            filter.PageSize);
    }
}
