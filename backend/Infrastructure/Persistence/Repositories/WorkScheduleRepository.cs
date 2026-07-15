using Microsoft.EntityFrameworkCore;
using SMIT.HR.Application.Abstractions.Persistence;
using SMIT.HR.Application.Attendance.Common;
using SMIT.HR.Application.Common.Models;
using SMIT.HR.Domain.Attendance;

namespace SMIT.HR.Infrastructure.Persistence.Repositories;

public sealed class WorkScheduleRepository : IWorkScheduleRepository
{
    private readonly HrDbContext _dbContext;

    public WorkScheduleRepository(HrDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task AddAsync(WorkSchedule schedule, CancellationToken cancellationToken)
    {
        return _dbContext.WorkSchedules.AddAsync(schedule, cancellationToken).AsTask();
    }

    public Task<bool> ExistsByCodeAsync(string code, Guid? excludeScheduleId, CancellationToken cancellationToken)
    {
        var normalizedCode = NormalizeCode(code);

        return _dbContext.WorkSchedules.AnyAsync(
            schedule => schedule.Code == normalizedCode
                        && (!excludeScheduleId.HasValue || schedule.Id != excludeScheduleId.Value),
            cancellationToken);
    }

    public Task<WorkSchedule?> GetByIdReadOnlyAsync(Guid scheduleId, CancellationToken cancellationToken)
    {
        return _dbContext.WorkSchedules
            .AsNoTracking()
            .Include(schedule => schedule.RestDays)
            .SingleOrDefaultAsync(schedule => schedule.Id == scheduleId, cancellationToken);
    }

    public async Task<PagedResult<WorkSchedule>> GetPagedAsync(
        WorkScheduleFilter filter,
        CancellationToken cancellationToken)
    {
        var query = _dbContext.WorkSchedules
            .AsNoTracking()
            .Include(schedule => schedule.RestDays)
            .AsQueryable();

        if (!filter.IncludeInactive)
        {
            query = query.Where(schedule => schedule.IsActive);
        }

        if (!string.IsNullOrWhiteSpace(filter.Search))
        {
            var searchTerm = filter.Search.Trim();
            query = query.Where(schedule =>
                schedule.Code.Contains(searchTerm)
                || schedule.NameEnglish.Contains(searchTerm)
                || schedule.NameArabic.Contains(searchTerm));
        }

        var totalCount = await query.CountAsync(cancellationToken);

        var schedules = await query
            .OrderBy(schedule => schedule.Code)
            .Skip((filter.PageNumber - 1) * filter.PageSize)
            .Take(filter.PageSize)
            .ToListAsync(cancellationToken);

        return new PagedResult<WorkSchedule>(schedules, totalCount, filter.PageNumber, filter.PageSize);
    }

    private static string NormalizeCode(string value)
    {
        return value.Trim().ToUpperInvariant();
    }
}
