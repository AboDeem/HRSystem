using FluentValidation;
using SMIT.HR.Application.Abstractions.Messaging;
using SMIT.HR.Application.Abstractions.Persistence;
using SMIT.HR.Application.Approvals.Common;
using SMIT.HR.Application.Approvals.Dtos;
using SMIT.HR.Application.Common.Exceptions;
using SMIT.HR.Domain.Approvals;
using SMIT.HR.Domain.Approvals.Enums;

namespace SMIT.HR.Application.Approvals.WorkflowDefinitions.Commands.UpdateApprovalWorkflowDefinition;

public sealed record UpdateApprovalWorkflowDefinitionCommand(
    Guid DefinitionId,
    string Code,
    string NameEnglish,
    string NameArabic,
    string? Description,
    bool RequiresApproval,
    bool IsActive,
    IReadOnlyCollection<ApprovalWorkflowStepInput> Steps) : ICommand<ApprovalWorkflowDefinitionDto>;

public sealed class UpdateApprovalWorkflowDefinitionCommandValidator
    : AbstractValidator<UpdateApprovalWorkflowDefinitionCommand>
{
    public UpdateApprovalWorkflowDefinitionCommandValidator()
    {
        RuleFor(x => x.DefinitionId).NotEmpty();
        RuleFor(x => x.Code).NotEmpty().MaximumLength(50);
        RuleFor(x => x.NameEnglish).NotEmpty().MaximumLength(150);
        RuleFor(x => x.NameArabic).NotEmpty().MaximumLength(150);
        RuleFor(x => x.Description).MaximumLength(500).When(x => !string.IsNullOrWhiteSpace(x.Description));
        RuleFor(x => x.Steps).NotNull();
        RuleFor(x => x.Steps)
            .Must(steps => steps.Select(step => step.StepOrder).Distinct().Count() == steps.Count)
            .WithMessage("Approval step order values must be unique.");
        RuleFor(x => x)
            .Must(x => !x.RequiresApproval || x.Steps.Count != 0)
            .WithMessage("Approval workflow requires at least one approval step.");
        RuleForEach(x => x.Steps).ChildRules(step =>
        {
            step.RuleFor(x => x.StepOrder).GreaterThan(0);
            step.RuleFor(x => x.Name).NotEmpty().MaximumLength(150);
            step.RuleFor(x => x.ApproverType).IsInEnum();
            step.RuleFor(x => x.ApproverRole).MaximumLength(100).When(x => !string.IsNullOrWhiteSpace(x.ApproverRole));
            step.RuleFor(x => x)
                .Must(x => x.ApproverType != ApproverType.Role || !string.IsNullOrWhiteSpace(x.ApproverRole))
                .WithMessage("Approver role is required for role-based approval steps.");
            step.RuleFor(x => x)
                .Must(x => x.ApproverType != ApproverType.SpecificEmployee
                           || (x.SpecificApproverEmployeeId.HasValue
                               && x.SpecificApproverEmployeeId.Value != Guid.Empty))
                .WithMessage("Specific approver employee id is required for employee-based approval steps.");
        });
    }
}

public sealed class UpdateApprovalWorkflowDefinitionCommandHandler
    : ICommandHandler<UpdateApprovalWorkflowDefinitionCommand, ApprovalWorkflowDefinitionDto>
{
    private readonly IApprovalWorkflowDefinitionRepository _workflowRepository;
    private readonly IEmployeeRepository _employeeRepository;
    private readonly IUnitOfWork _unitOfWork;

    public UpdateApprovalWorkflowDefinitionCommandHandler(
        IApprovalWorkflowDefinitionRepository workflowRepository,
        IEmployeeRepository employeeRepository,
        IUnitOfWork unitOfWork)
    {
        _workflowRepository = workflowRepository;
        _employeeRepository = employeeRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<ApprovalWorkflowDefinitionDto> Handle(
        UpdateApprovalWorkflowDefinitionCommand request,
        CancellationToken cancellationToken)
    {
        var definition = await _workflowRepository.GetByIdAsync(request.DefinitionId, cancellationToken);
        if (definition is null)
        {
            throw new NotFoundException($"Approval workflow definition '{request.DefinitionId}' was not found.");
        }

        if (await _workflowRepository.ExistsByCodeAsync(request.Code, request.DefinitionId, cancellationToken))
        {
            throw new ConflictException($"Approval workflow code '{request.Code}' already exists.");
        }

        await ValidateSpecificApproversAsync(request.Steps, cancellationToken);

        definition.UpdateDetails(
            request.Code,
            request.NameEnglish,
            request.NameArabic,
            request.Description,
            request.RequiresApproval);

        definition.ReplaceSteps(CreateSteps(definition.Id, request.Steps));

        if (request.IsActive)
        {
            definition.Activate();
        }
        else
        {
            definition.Deactivate();
        }

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return definition.ToDto();
    }

    private async Task ValidateSpecificApproversAsync(
        IEnumerable<ApprovalWorkflowStepInput> steps,
        CancellationToken cancellationToken)
    {
        var approverIds = steps
            .Where(step => step.ApproverType == ApproverType.SpecificEmployee)
            .Select(step => step.SpecificApproverEmployeeId)
            .Where(id => id.HasValue)
            .Select(id => id!.Value)
            .Distinct();

        foreach (var approverId in approverIds)
        {
            if (!await _employeeRepository.ExistsByIdAsync(approverId, cancellationToken))
            {
                throw new NotFoundException($"Specific approver employee '{approverId}' was not found.");
            }
        }
    }

    private static IReadOnlyCollection<ApprovalWorkflowStepDefinition> CreateSteps(
        Guid definitionId,
        IEnumerable<ApprovalWorkflowStepInput> steps)
    {
        return steps
            .Select(step => ApprovalWorkflowStepDefinition.Create(
                definitionId,
                step.StepOrder,
                step.Name,
                step.ApproverType,
                step.ApproverRole,
                step.SpecificApproverEmployeeId,
                step.IsRequired,
                step.IsActive))
            .ToArray();
    }
}
