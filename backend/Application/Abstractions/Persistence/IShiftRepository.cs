using SMIT.HR.Application.Attendance.Common;
using SMIT.HR.Application.Common.Models;
using SMIT.HR.Domain.Attendance;

namespace SMIT.HR.Application.Abstractions.Persistence;

public interface IShiftRepository
{
    Task AddAsync(Shift shift, CancellationToken cancellationToken);

    Task<bool> ExistsByCodeAsync(string code, Guid? excludeShiftId, CancellationToken cancellationToken);

    Task<Shift?> GetByIdReadOnlyAsync(Guid shiftId, CancellationToken cancellationToken);

    Task<PagedResult<Shift>> GetPagedAsync(ShiftFilter filter, CancellationToken cancellationToken);
}
