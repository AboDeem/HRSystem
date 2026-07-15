using SMIT.HR.Application.Common.Models;
using SMIT.HR.Application.Leave.Common;
using SMIT.HR.Domain.Leave;

namespace SMIT.HR.Application.Abstractions.Persistence;

public interface ILeaveBalanceRepository
{
    Task AddAsync(LeaveBalance balance, CancellationToken cancellationToken);
    Task<bool> ExistsAsync(Guid employeeId, Guid leaveTypeId, int year, Guid? excludeBalanceId, CancellationToken cancellationToken);
    Task<LeaveBalance?> GetByIdReadOnlyAsync(Guid balanceId, CancellationToken cancellationToken);
    Task<LeaveBalance?> GetByEmployeeTypeYearReadOnlyAsync(Guid employeeId, Guid leaveTypeId, int year, CancellationToken cancellationToken);
    Task<PagedResult<LeaveBalance>> GetPagedAsync(LeaveBalanceFilter filter, CancellationToken cancellationToken);
}
