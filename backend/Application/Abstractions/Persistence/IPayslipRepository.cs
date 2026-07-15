using SMIT.HR.Application.Common.Models;
using SMIT.HR.Application.Payroll.Common;
using SMIT.HR.Domain.Payroll.Payslips;

namespace SMIT.HR.Application.Abstractions.Persistence;

public interface IPayslipRepository
{
    Task AddRangeAsync(IEnumerable<Payslip> payslips, CancellationToken cancellationToken);

    Task<Payslip?> GetByIdReadOnlyAsync(Guid payslipId, CancellationToken cancellationToken);

    Task<IReadOnlyCollection<Payslip>> GetByPayrollRunReadOnlyAsync(Guid payrollRunId, CancellationToken cancellationToken);

    Task<IReadOnlyCollection<Guid>> GetExistingPayrollRunEmployeeIdsAsync(
        Guid payrollRunId,
        CancellationToken cancellationToken);

    Task<PagedResult<Payslip>> GetPagedAsync(PayslipFilter filter, CancellationToken cancellationToken);
}
