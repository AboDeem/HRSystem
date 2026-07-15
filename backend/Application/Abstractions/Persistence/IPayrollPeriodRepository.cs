using SMIT.HR.Application.Common.Models;
using SMIT.HR.Application.Payroll.Common;
using SMIT.HR.Domain.Payroll.PayrollRuns;

namespace SMIT.HR.Application.Abstractions.Persistence;

public interface IPayrollPeriodRepository
{
    Task AddAsync(PayrollPeriod period, CancellationToken cancellationToken);
    Task<bool> ExistsByCodeAsync(string code, Guid? excludePeriodId, CancellationToken cancellationToken);
    Task<PayrollPeriod?> GetByIdReadOnlyAsync(Guid periodId, CancellationToken cancellationToken);
    Task<PagedResult<PayrollPeriod>> GetPagedAsync(PayrollPeriodFilter filter, CancellationToken cancellationToken);
}
