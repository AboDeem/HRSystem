using FluentValidation;
using SMIT.HR.Application.Abstractions.Messaging;
using SMIT.HR.Application.Abstractions.Persistence;
using SMIT.HR.Application.Approvals.Common;
using SMIT.HR.Application.Approvals.Dtos;
using SMIT.HR.Application.Common.Exceptions;

namespace SMIT.HR.Application.Approvals.WorkflowDefinitions.Queries.GetApprovalWorkflowDefinitionById;

public sealed record GetApprovalWorkflowDefinitionByIdQuery(Guid DefinitionId)
    : IQuery<ApprovalWorkflowDefinitionDto>;

public sealed class GetApprovalWorkflowDefinitionByIdQueryValidator
    : AbstractValidator<GetApprovalWorkflowDefinitionByIdQuery>
{
    public GetApprovalWorkflowDefinitionByIdQueryValidator()
    {
        RuleFor(x => x.DefinitionId).NotEmpty();
    }
}

public sealed class GetApprovalWorkflowDefinitionByIdQueryHandler
    : IQueryHandler<GetApprovalWorkflowDefinitionByIdQuery, ApprovalWorkflowDefinitionDto>
{
    private readonly IApprovalWorkflowDefinitionRepository _workflowRepository;

    public GetApprovalWorkflowDefinitionByIdQueryHandler(
        IApprovalWorkflowDefinitionRepository workflowRepository)
    {
        _workflowRepository = workflowRepository;
    }

    public async Task<ApprovalWorkflowDefinitionDto> Handle(
        GetApprovalWorkflowDefinitionByIdQuery request,
        CancellationToken cancellationToken)
    {
        var definition = await _workflowRepository.GetByIdReadOnlyAsync(request.DefinitionId, cancellationToken);
        if (definition is null)
        {
            throw new NotFoundException($"Approval workflow definition '{request.DefinitionId}' was not found.");
        }

        return definition.ToDto();
    }
}
