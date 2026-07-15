using Microsoft.EntityFrameworkCore;
using SMIT.HR.Application.Abstractions.Persistence;
using SMIT.HR.Application.Attendance.Common;
using SMIT.HR.Application.Common.Models;
using SMIT.HR.Domain.Attendance;

namespace SMIT.HR.Infrastructure.Persistence.Repositories;

public sealed class AttendanceRecordRepository : IAttendanceRecordRepository
{
    private readonly HrDbContext _dbContext;

    public AttendanceRecordRepository(HrDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task AddAsync(AttendanceRecord record, CancellationToken cancellationToken)
    {
        return _dbContext.AttendanceRecords.AddAsync(record, cancellationToken).AsTask();
    }

    public Task<AttendanceRecord?> GetByIdReadOnlyAsync(Guid recordId, CancellationToken cancellationToken)
    {
        return _dbContext.AttendanceRecords
            .AsNoTracking()
            .SingleOrDefaultAsync(record => record.Id == recordId, cancellationToken);
    }

    public async Task<PagedResult<AttendanceRecord>> GetPagedAsync(
        AttendanceRecordFilter filter,
        CancellationToken cancellationToken)
    {
        var query = _dbContext.AttendanceRecords.AsNoTracking().AsQueryable();

        if (filter.EmployeeId.HasValue)
        {
            query = query.Where(record => record.EmployeeId == filter.EmployeeId.Value);
        }

        if (filter.WorkDateFrom.HasValue)
        {
            query = query.Where(record => record.WorkDate >= filter.WorkDateFrom.Value);
        }

        if (filter.WorkDateTo.HasValue)
        {
            query = query.Where(record => record.WorkDate <= filter.WorkDateTo.Value);
        }

        var totalCount = await query.CountAsync(cancellationToken);

        var records = await query
            .OrderByDescending(record => record.WorkDate)
            .ThenBy(record => record.EmployeeId)
            .Skip((filter.PageNumber - 1) * filter.PageSize)
            .Take(filter.PageSize)
            .ToListAsync(cancellationToken);

        return new PagedResult<AttendanceRecord>(records, totalCount, filter.PageNumber, filter.PageSize);
    }
}
