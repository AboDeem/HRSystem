using SMIT.HR.Application.Payroll.Common;

namespace SMIT.HR.Application.Abstractions.Persistence;

public interface IPayrollRunCalculationSourceRepository
{
    Task<IReadOnlyCollection<PayrollRunCalculationSource>> GetSourcesAsync(
        DateOnly periodStartDate,
        DateOnly periodEndDate,
        Guid? payrollGroupId,
        CancellationToken cancellationToken);
}
