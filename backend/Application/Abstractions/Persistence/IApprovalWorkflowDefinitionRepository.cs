using SMIT.HR.Application.Approvals.Common;
using SMIT.HR.Application.Common.Models;
using SMIT.HR.Domain.Approvals;

namespace SMIT.HR.Application.Abstractions.Persistence;

public interface IApprovalWorkflowDefinitionRepository
{
    Task AddAsync(ApprovalWorkflowDefinition definition, CancellationToken cancellationToken);

    Task<bool> ExistsByCodeAsync(string code, Guid? excludeDefinitionId, CancellationToken cancellationToken);

    Task<ApprovalWorkflowDefinition?> GetByIdAsync(Guid definitionId, CancellationToken cancellationToken);

    Task<ApprovalWorkflowDefinition?> GetByIdReadOnlyAsync(Guid definitionId, CancellationToken cancellationToken);

    Task<PagedResult<ApprovalWorkflowDefinition>> GetPagedAsync(
        ApprovalWorkflowDefinitionFilter filter,
        CancellationToken cancellationToken);
}
