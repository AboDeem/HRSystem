using SMIT.HR.Application.Attendance.Common;
using SMIT.HR.Application.Common.Models;
using SMIT.HR.Domain.Attendance;

namespace SMIT.HR.Application.Abstractions.Persistence;

public interface IAttendanceRecordRepository
{
    Task AddAsync(AttendanceRecord record, CancellationToken cancellationToken);

    Task<AttendanceRecord?> GetByIdReadOnlyAsync(Guid recordId, CancellationToken cancellationToken);

    Task<PagedResult<AttendanceRecord>> GetPagedAsync(
        AttendanceRecordFilter filter,
        CancellationToken cancellationToken);
}
