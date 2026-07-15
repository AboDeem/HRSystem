using SMIT.HR.Application.Common.Models;
using SMIT.HR.Application.Organization.Common;
using SMIT.HR.Domain.Organization;

namespace SMIT.HR.Application.Abstractions.Persistence;

public interface IDepartmentRepository
{
    Task AddAsync(Department department, CancellationToken cancellationToken);

    Task<bool> ExistsByCodeAsync(string code, Guid? excludeDepartmentId, CancellationToken cancellationToken);

    Task<Department?> GetByIdAsync(Guid departmentId, CancellationToken cancellationToken);

    Task<Department?> GetByIdReadOnlyAsync(Guid departmentId, CancellationToken cancellationToken);

    Task<PagedResult<Department>> GetPagedAsync(OrganizationFilter filter, CancellationToken cancellationToken);
}
