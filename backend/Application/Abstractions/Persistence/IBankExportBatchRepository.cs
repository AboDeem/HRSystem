using SMIT.HR.Application.Common.Models;
using SMIT.HR.Application.Payroll.Common;
using SMIT.HR.Domain.Payroll.BankExports;

namespace SMIT.HR.Application.Abstractions.Persistence;

public interface IBankExportBatchRepository
{
    Task AddAsync(BankExportBatch bankExportBatch, CancellationToken cancellationToken);

    Task<bool> ExistsByIdAsync(Guid bankExportBatchId, CancellationToken cancellationToken);

    Task<BankExportBatch?> GetByIdAsync(Guid bankExportBatchId, CancellationToken cancellationToken);

    Task<BankExportBatch?> GetByIdReadOnlyAsync(Guid bankExportBatchId, CancellationToken cancellationToken);

    Task<BankExportBatch?> GetActiveByPayrollRunReadOnlyAsync(Guid payrollRunId, CancellationToken cancellationToken);

    Task<PagedResult<BankExportBatch>> GetPagedAsync(
        BankExportBatchFilter filter,
        CancellationToken cancellationToken);

    Task<PagedResult<BankExportLine>> GetLinesAsync(
        Guid bankExportBatchId,
        BankExportLineFilter filter,
        CancellationToken cancellationToken);
}
