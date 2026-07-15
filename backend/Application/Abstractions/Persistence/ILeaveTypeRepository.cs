using SMIT.HR.Application.Common.Models;
using SMIT.HR.Application.Leave.Common;
using SMIT.HR.Domain.Leave;

namespace SMIT.HR.Application.Abstractions.Persistence;

public interface ILeaveTypeRepository
{
    Task AddAsync(LeaveType leaveType, CancellationToken cancellationToken);
    Task<bool> ExistsByCodeAsync(string code, Guid? excludeLeaveTypeId, CancellationToken cancellationToken);
    Task<LeaveType?> GetByIdReadOnlyAsync(Guid leaveTypeId, CancellationToken cancellationToken);
    Task<PagedResult<LeaveType>> GetPagedAsync(LeaveTypeFilter filter, CancellationToken cancellationToken);
}
