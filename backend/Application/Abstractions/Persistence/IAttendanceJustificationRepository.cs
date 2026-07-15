using SMIT.HR.Application.Attendance.Common;
using SMIT.HR.Application.Common.Models;
using SMIT.HR.Domain.Attendance;

namespace SMIT.HR.Application.Abstractions.Persistence;

public interface IAttendanceJustificationRepository
{
    Task AddAsync(AttendanceJustification justification, CancellationToken cancellationToken);

    Task<AttendanceJustification?> GetByIdReadOnlyAsync(Guid justificationId, CancellationToken cancellationToken);

    Task<PagedResult<AttendanceJustification>> GetPagedAsync(
        AttendanceJustificationFilter filter,
        CancellationToken cancellationToken);
}
