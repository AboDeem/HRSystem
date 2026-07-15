using SMIT.HR.Application.Common.Models;
using SMIT.HR.Application.Organization.Common;
using SMIT.HR.Domain.Organization;

namespace SMIT.HR.Application.Abstractions.Persistence;

public interface IJobTitleRepository
{
    Task AddAsync(JobTitle jobTitle, CancellationToken cancellationToken);

    Task<bool> ExistsByCodeAsync(string code, Guid? excludeJobTitleId, CancellationToken cancellationToken);

    Task<JobTitle?> GetByIdAsync(Guid jobTitleId, CancellationToken cancellationToken);

    Task<JobTitle?> GetByIdReadOnlyAsync(Guid jobTitleId, CancellationToken cancellationToken);

    Task<PagedResult<JobTitle>> GetPagedAsync(OrganizationFilter filter, CancellationToken cancellationToken);
}
