using SMIT.HR.Application.Common.Models;
using SMIT.HR.Application.Organization.Common;
using SMIT.HR.Domain.Organization;

namespace SMIT.HR.Application.Abstractions.Persistence;

public interface IBranchRepository
{
    Task AddAsync(Branch branch, CancellationToken cancellationToken);

    Task<bool> ExistsByCodeAsync(string code, Guid? excludeBranchId, CancellationToken cancellationToken);

    Task<Branch?> GetByIdAsync(Guid branchId, CancellationToken cancellationToken);

    Task<Branch?> GetByIdReadOnlyAsync(Guid branchId, CancellationToken cancellationToken);

    Task<PagedResult<Branch>> GetPagedAsync(OrganizationFilter filter, CancellationToken cancellationToken);
}
