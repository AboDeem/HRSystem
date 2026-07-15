using SMIT.HR.Application.Common.Models;
using SMIT.HR.Application.Payroll.Common;
using SMIT.HR.Domain.Payroll.Wps;

namespace SMIT.HR.Application.Abstractions.Persistence;

public interface IWpsFileRepository
{
    Task AddAsync(WpsFile wpsFile, CancellationToken cancellationToken);

    Task<bool> ExistsByIdAsync(Guid wpsFileId, CancellationToken cancellationToken);

    Task<WpsFile?> GetByIdAsync(Guid wpsFileId, CancellationToken cancellationToken);

    Task<WpsFile?> GetByIdReadOnlyAsync(Guid wpsFileId, CancellationToken cancellationToken);

    Task<WpsFile?> GetActiveByPayrollRunReadOnlyAsync(Guid payrollRunId, CancellationToken cancellationToken);

    Task<PagedResult<WpsFile>> GetPagedAsync(WpsFileFilter filter, CancellationToken cancellationToken);

    Task<PagedResult<WpsFileLine>> GetLinesAsync(
        Guid wpsFileId,
        WpsFileLineFilter filter,
        CancellationToken cancellationToken);
}
