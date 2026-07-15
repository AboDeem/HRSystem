using SMIT.HR.Application.Common.Models;
using SMIT.HR.Application.Leave.Common;
using SMIT.HR.Domain.Leave;

namespace SMIT.HR.Application.Abstractions.Persistence;

public interface ILeaveRequestRepository
{
    Task AddAsync(LeaveRequest request, CancellationToken cancellationToken);
    Task<bool> HasOverlappingRequestAsync(Guid employeeId, DateOnly startDate, DateOnly endDate, CancellationToken cancellationToken);
    Task<LeaveRequest?> GetByIdReadOnlyAsync(Guid requestId, CancellationToken cancellationToken);
    Task<PagedResult<LeaveRequest>> GetPagedAsync(LeaveRequestFilter filter, CancellationToken cancellationToken);
}
