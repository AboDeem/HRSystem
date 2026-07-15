using SMIT.HR.Domain.Employees.Lifecycle;

namespace SMIT.HR.API.Contracts.EmployeeLifecycle;

public sealed class UpdateEmployeeLifecycleMetadataRequest
{
    public OnboardingStatus OnboardingStatus { get; init; } = OnboardingStatus.NotStarted;

    public OffboardingStatus OffboardingStatus { get; init; } = OffboardingStatus.NotApplicable;

    public bool IsProbationTrackingEnabled { get; init; }

    public DateOnly? ProbationStartDate { get; init; }

    public DateOnly? ProbationEndDate { get; init; }

    public DateOnly? ProbationReviewDueDate { get; init; }

    public bool IsContractExpiryTrackingEnabled { get; init; }

    public int ContractExpiryNotificationDays { get; init; } = 30;

    public bool IsDocumentExpiryTrackingEnabled { get; init; }

    public int DocumentExpiryNotificationDays { get; init; } = 30;

    public string? Notes { get; init; }
}
