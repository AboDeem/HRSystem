using FluentValidation;
using SMIT.HR.Application.Abstractions.Messaging;
using SMIT.HR.Application.Abstractions.Persistence;
using SMIT.HR.Application.Common.Exceptions;

namespace SMIT.HR.Application.Approvals.WorkflowDefinitions.Commands.DeactivateApprovalWorkflowDefinition;

public sealed record DeactivateApprovalWorkflowDefinitionCommand(Guid DefinitionId) : ICommand<bool>;

public sealed class DeactivateApprovalWorkflowDefinitionCommandValidator
    : AbstractValidator<DeactivateApprovalWorkflowDefinitionCommand>
{
    public DeactivateApprovalWorkflowDefinitionCommandValidator()
    {
        RuleFor(x => x.DefinitionId).NotEmpty();
    }
}

public sealed class DeactivateApprovalWorkflowDefinitionCommandHandler
    : ICommandHandler<DeactivateApprovalWorkflowDefinitionCommand, bool>
{
    private readonly IApprovalWorkflowDefinitionRepository _workflowRepository;
    private readonly IUnitOfWork _unitOfWork;

    public DeactivateApprovalWorkflowDefinitionCommandHandler(
        IApprovalWorkflowDefinitionRepository workflowRepository,
        IUnitOfWork unitOfWork)
    {
        _workflowRepository = workflowRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<bool> Handle(
        DeactivateApprovalWorkflowDefinitionCommand request,
        CancellationToken cancellationToken)
    {
        var definition = await _workflowRepository.GetByIdAsync(request.DefinitionId, cancellationToken);
        if (definition is null)
        {
            throw new NotFoundException($"Approval workflow definition '{request.DefinitionId}' was not found.");
        }

        definition.Deactivate();
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return true;
    }
}
