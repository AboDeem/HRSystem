using SMIT.HR.Application.Common.Models;
using SMIT.HR.Application.Payroll.Common;
using SMIT.HR.Domain.Payroll.PayrollRuns;

namespace SMIT.HR.Application.Abstractions.Persistence;

public interface IPayrollRunRepository
{
    Task AddAsync(PayrollRun run, CancellationToken cancellationToken);
    Task<bool> ExistsForPeriodGroupAsync(Guid payrollPeriodId, Guid? payrollGroupId, Guid? excludeRunId, CancellationToken cancellationToken);
    Task<bool> ExistsByIdAsync(Guid runId, CancellationToken cancellationToken);
    Task<PayrollRun?> GetByIdAsync(Guid runId, CancellationToken cancellationToken);
    Task<PayrollRun?> GetByIdReadOnlyAsync(Guid runId, CancellationToken cancellationToken);
    Task<PagedResult<PayrollRun>> GetPagedAsync(PayrollRunFilter filter, CancellationToken cancellationToken);
    Task<PagedResult<PayrollRunEmployee>> GetEmployeeResultsAsync(Guid runId, PayrollRunEmployeeFilter filter, CancellationToken cancellationToken);
    Task<PagedResult<PayrollRunLine>> GetLineSnapshotsAsync(Guid runId, PayrollRunLineFilter filter, CancellationToken cancellationToken);
    void MarkCalculationResultsAsAdded(PayrollRun run);
}
