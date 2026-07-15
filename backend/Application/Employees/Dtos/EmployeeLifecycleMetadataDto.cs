using SMIT.HR.Domain.Employees.Lifecycle;

namespace SMIT.HR.Application.Employees.Dtos;

public sealed record EmployeeLifecycleMetadataDto(
    Guid Id,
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
    string? Notes,
    DateTime CreatedAtUtc,
    DateTime? ModifiedAtUtc);
