using FluentValidation;
using SMIT.HR.Application.Abstractions.Messaging;
using SMIT.HR.Application.Abstractions.Persistence;
using SMIT.HR.Application.Common.Exceptions;
using SMIT.HR.Application.Employees.Common;
using SMIT.HR.Application.Employees.Dtos;
using SMIT.HR.Domain.Employees.Lifecycle;

namespace SMIT.HR.Application.Employees.Lifecycle.Commands.UpdateEmployeeLifecycleMetadata;

public sealed record UpdateEmployeeLifecycleMetadataCommand(
    Guid EmployeeId,
    OnboardingStatus OnboardingStatus,
    OffboardingStatus OffboardingStatus,
    bool IsProbationTrackingEnabled,
    DateOnly? ProbationStartDate,
    DateOnly? ProbationEndDate,
    DateOnly? ProbationReviewDueDate,
    bool IsContractExpiryTrackingEnabled,
    int ContractExpiryNotificationDays,
    bool IsDocumentExpiryTrackingEnabled,
    int DocumentExpiryNotificationDays,
    string? Notes) : ICommand<EmployeeLifecycleMetadataDto>;

public sealed class UpdateEmployeeLifecycleMetadataCommandValidator
    : AbstractValidator<UpdateEmployeeLifecycleMetadataCommand>
{
    public UpdateEmployeeLifecycleMetadataCommandValidator()
    {
        RuleFor(x => x.EmployeeId).NotEmpty();
        RuleFor(x => x.OnboardingStatus).IsInEnum();
        RuleFor(x => x.OffboardingStatus).IsInEnum();
        RuleFor(x => x.ContractExpiryNotificationDays).InclusiveBetween(1, 365);
        RuleFor(x => x.DocumentExpiryNotificationDays).InclusiveBetween(1, 365);
        RuleFor(x => x.Notes).MaximumLength(1000).When(x => !string.IsNullOrWhiteSpace(x.Notes));
        RuleFor(x => x)
            .Must(x => !x.ProbationStartDate.HasValue
                       || !x.ProbationEndDate.HasValue
                       || x.ProbationEndDate.Value >= x.ProbationStartDate.Value)
            .WithMessage("Probation end date cannot be earlier than probation start date.");
        RuleFor(x => x)
            .Must(x => !x.ProbationStartDate.HasValue
                       || !x.ProbationReviewDueDate.HasValue
                       || x.ProbationReviewDueDate.Value >= x.ProbationStartDate.Value)
            .WithMessage("Probation review due date cannot be earlier than probation start date.");
    }
}

public sealed class UpdateEmployeeLifecycleMetadataCommandHandler
    : ICommandHandler<UpdateEmployeeLifecycleMetadataCommand, EmployeeLifecycleMetadataDto>
{
    private readonly IEmployeeRepository _employeeRepository;
    private readonly IEmployeeLifecycleMetadataRepository _metadataRepository;
    private readonly IUnitOfWork _unitOfWork;

    public UpdateEmployeeLifecycleMetadataCommandHandler(
        IEmployeeRepository employeeRepository,
        IEmployeeLifecycleMetadataRepository metadataRepository,
        IUnitOfWork unitOfWork)
    {
        _employeeRepository = employeeRepository;
        _metadataRepository = metadataRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<EmployeeLifecycleMetadataDto> Handle(
        UpdateEmployeeLifecycleMetadataCommand request,
        CancellationToken cancellationToken)
    {
        if (await _employeeRepository.GetByIdReadOnlyAsync(request.EmployeeId, cancellationToken) is null)
        {
            throw new NotFoundException($"Employee '{request.EmployeeId}' was not found.");
        }

        var metadata = await _metadataRepository.GetByEmployeeIdAsync(request.EmployeeId, cancellationToken);
        if (metadata is null)
        {
            metadata = EmployeeLifecycleMetadata.Create(
                request.EmployeeId,
                request.OnboardingStatus,
                request.OffboardingStatus,
                request.IsProbationTrackingEnabled,
                request.ProbationStartDate,
                request.ProbationEndDate,
                request.ProbationReviewDueDate,
                request.IsContractExpiryTrackingEnabled,
                request.ContractExpiryNotificationDays,
                request.IsDocumentExpiryTrackingEnabled,
                request.DocumentExpiryNotificationDays,
                request.Notes);

            await _metadataRepository.AddAsync(metadata, cancellationToken);
        }
        else
        {
            metadata.UpdateReadiness(
                request.OnboardingStatus,
                request.OffboardingStatus,
                request.IsProbationTrackingEnabled,
                request.ProbationStartDate,
                request.ProbationEndDate,
                request.ProbationReviewDueDate,
                request.IsContractExpiryTrackingEnabled,
                request.ContractExpiryNotificationDays,
                request.IsDocumentExpiryTrackingEnabled,
                request.DocumentExpiryNotificationDays,
                request.Notes);
        }

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return metadata.ToDto();
    }
}
