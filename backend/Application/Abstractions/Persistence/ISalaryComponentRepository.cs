using SMIT.HR.Application.Common.Models;
using SMIT.HR.Application.Payroll.Common;
using SMIT.HR.Domain.Payroll;

namespace SMIT.HR.Application.Abstractions.Persistence;

public interface ISalaryComponentRepository
{
    Task AddAsync(SalaryComponent component, CancellationToken cancellationToken);

    Task<bool> ExistsByCodeAsync(string code, Guid? excludeComponentId, CancellationToken cancellationToken);

    Task<SalaryComponent?> GetByIdAsync(Guid componentId, CancellationToken cancellationToken);

    Task<SalaryComponent?> GetByIdReadOnlyAsync(Guid componentId, CancellationToken cancellationToken);

    Task<PagedResult<SalaryComponent>> GetPagedAsync(SalaryComponentFilter filter, CancellationToken cancellationToken);
}
