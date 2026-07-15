using FluentValidation;
using SMIT.HR.Application.Abstractions.Messaging;
using SMIT.HR.Application.Abstractions.Persistence;
using SMIT.HR.Application.Approvals.Common;
using SMIT.HR.Application.Approvals.Dtos;
using SMIT.HR.Application.Common.Models;

namespace SMIT.HR.Application.Approvals.WorkflowDefinitions.Queries.GetApprovalWorkflowDefinitions;

public sealed record GetApprovalWorkflowDefinitionsQuery(
    int PageNumber = 1,
    int PageSize = 20,
    string? Search = null,
    bool IncludeInactive = false) : IQuery<PagedResult<ApprovalWorkflowDefinitionDto>>;

public sealed class GetApprovalWorkflowDefinitionsQueryValidator
    : AbstractValidator<GetApprovalWorkflowDefinitionsQuery>
{
    public GetApprovalWorkflowDefinitionsQueryValidator()
    {
        RuleFor(x => x.PageNumber).GreaterThan(0);
        RuleFor(x => x.PageSize).InclusiveBetween(1, 100);
        RuleFor(x => x.Search).MaximumLength(100).When(x => !string.IsNullOrWhiteSpace(x.Search));
    }
}

public sealed class GetApprovalWorkflowDefinitionsQueryHandler
    : IQueryHandler<GetApprovalWorkflowDefinitionsQuery, PagedResult<ApprovalWorkflowDefinitionDto>>
{
    private readonly IApprovalWorkflowDefinitionRepository _workflowRepository;

    public GetApprovalWorkflowDefinitionsQueryHandler(IApprovalWorkflowDefinitionRepository workflowRepository)
    {
        _workflowRepository = workflowRepository;
    }

    public async Task<PagedResult<ApprovalWorkflowDefinitionDto>> Handle(
        GetApprovalWorkflowDefinitionsQuery request,
        CancellationToken cancellationToken)
    {
        var filter = new ApprovalWorkflowDefinitionFilter(
            request.PageNumber,
            request.PageSize,
            request.Search,
            request.IncludeInactive);

        var definitions = await _workflowRepository.GetPagedAsync(filter, cancellationToken);
        return definitions.ToDtoResult();
    }
}
