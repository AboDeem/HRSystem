using SMIT.HR.Application.Attendance.Common;
using SMIT.HR.Application.Common.Models;
using SMIT.HR.Domain.Attendance;

namespace SMIT.HR.Application.Abstractions.Persistence;

public interface IWorkScheduleRepository
{
    Task AddAsync(WorkSchedule schedule, CancellationToken cancellationToken);

    Task<bool> ExistsByCodeAsync(string code, Guid? excludeScheduleId, CancellationToken cancellationToken);

    Task<WorkSchedule?> GetByIdReadOnlyAsync(Guid scheduleId, CancellationToken cancellationToken);

    Task<PagedResult<WorkSchedule>> GetPagedAsync(WorkScheduleFilter filter, CancellationToken cancellationToken);
}
