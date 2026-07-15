using SMIT.HR.Application.Common.Models;
using SMIT.HR.Application.Payroll.Common;
using SMIT.HR.Domain.Payroll;

namespace SMIT.HR.Application.Abstractions.Persistence;

public interface IPayrollGroupRepository
{
    Task AddAsync(PayrollGroup group, CancellationToken cancellationToken);

    Task<bool> ExistsByCodeAsync(string code, Guid? excludeGroupId, CancellationToken cancellationToken);

    Task<PayrollGroup?> GetByIdAsync(Guid groupId, CancellationToken cancellationToken);

    Task<PayrollGroup?> GetByIdReadOnlyAsync(Guid groupId, CancellationToken cancellationToken);

    Task<PagedResult<PayrollGroup>> GetPagedAsync(PayrollGroupFilter filter, CancellationToken cancellationToken);
}
