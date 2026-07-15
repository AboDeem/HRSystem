using SMIT.HR.Domain.Common;

namespace SMIT.HR.Domain.Employees.Lifecycle;

public sealed class EmployeeLifecycleMetadata : AuditableEntity
{
    private EmployeeLifecycleMetadata()
    {
    }

    private EmployeeLifecycleMetadata(
        Guid employeeId,
        OnboardingStatus onboardingStatus,
        OffboardingStatus offboardingStatus,
        bool isProbationTrackingEnabled,
        DateOnly? probationStartDate,
        DateOnly? probationEndDate,
        DateOnly? probationReviewDueDate,
        bool isContractExpiryTrackingEnabled,
        int contractExpiryNotificationDays,
        bool isDocumentExpiryTrackingEnabled,
        int documentExpiryNotificationDays,
        string? notes)
    {
        ValidateEmployeeId(employeeId);

        EmployeeId = employeeId;

        UpdateReadiness(
            onboardingStatus,
            offboardingStatus,
            isProbationTrackingEnabled,
            probationStartDate,
            probationEndDate,
            probationReviewDueDate,
            isContractExpiryTrackingEnabled,
            contractExpiryNotificationDays,
            isDocumentExpiryTrackingEnabled,
            documentExpiryNotificationDays,
            notes);
    }

    public Guid EmployeeId { get; private set; }

    public OnboardingStatus OnboardingStatus { get; private set; }

    public OffboardingStatus OffboardingStatus { get; private set; }

    public bool IsProbationTrackingEnabled { get; private set; }

    public DateOnly? ProbationStartDate { get; private set; }

    public DateOnly? ProbationEndDate { get; private set; }

    public DateOnly? ProbationReviewDueDate { get; private set; }

    public bool IsContractExpiryTrackingEnabled { get; private set; }

    public int ContractExpiryNotificationDays { get; private set; }

    public bool IsDocumentExpiryTrackingEnabled { get; private set; }

    public int DocumentExpiryNotificationDays { get; private set; }

    public string? Notes { get; private set; }

    public static EmployeeLifecycleMetadata Create(
        Guid employeeId,
        OnboardingStatus onboardingStatus,
        OffboardingStatus offboardingStatus,
        bool isProbationTrackingEnabled,
        DateOnly? probationStartDate,
        DateOnly? probationEndDate,
        DateOnly? probationReviewDueDate,
        bool isContractExpiryTrackingEnabled,
        int contractExpiryNotificationDays,
        bool isDocumentExpiryTrackingEnabled,
        int documentExpiryNotificationDays,
        string? notes)
    {
        return new EmployeeLifecycleMetadata(
            employeeId,
            onboardingStatus,
            offboardingStatus,
            isProbationTrackingEnabled,
            probationStartDate,
            probationEndDate,
            probationReviewDueDate,
            isContractExpiryTrackingEnabled,
            contractExpiryNotificationDays,
            isDocumentExpiryTrackingEnabled,
            documentExpiryNotificationDays,
            notes);
    }

    public void UpdateReadiness(
        OnboardingStatus onboardingStatus,
        OffboardingStatus offboardingStatus,
        bool isProbationTrackingEnabled,
        DateOnly? probationStartDate,
        DateOnly? probationEndDate,
        DateOnly? probationReviewDueDate,
        bool isContractExpiryTrackingEnabled,
        int contractExpiryNotificationDays,
        bool isDocumentExpiryTrackingEnabled,
        int documentExpiryNotificationDays,
        string? notes)
    {
        ValidateProbationDates(probationStartDate, probationEndDate, probationReviewDueDate);
        ValidateNotificationDays(contractExpiryNotificationDays, nameof(contractExpiryNotificationDays));
        ValidateNotificationDays(documentExpiryNotificationDays, nameof(documentExpiryNotificationDays));

        OnboardingStatus = onboardingStatus;
        OffboardingStatus = offboardingStatus;
        IsProbationTrackingEnabled = isProbationTrackingEnabled;
        ProbationStartDate = probationStartDate;
        ProbationEndDate = probationEndDate;
        ProbationReviewDueDate = probationReviewDueDate;
        IsContractExpiryTrackingEnabled = isContractExpiryTrackingEnabled;
        ContractExpiryNotificationDays = contractExpiryNotificationDays;
        IsDocumentExpiryTrackingEnabled = isDocumentExpiryTrackingEnabled;
        DocumentExpiryNotificationDays = documentExpiryNotificationDays;
        Notes = NormalizeOptionalDisplayValue(notes);
    }

    private static void ValidateEmployeeId(Guid employeeId)
    {
        if (employeeId == Guid.Empty)
        {
            throw new ArgumentException("Employee id is required.", nameof(employeeId));
        }
    }

    private static void ValidateProbationDates(
        DateOnly? probationStartDate,
        DateOnly? probationEndDate,
        DateOnly? probationReviewDueDate)
    {
        if (probationStartDate.HasValue
            && probationEndDate.HasValue
            && probationEndDate.Value < probationStartDate.Value)
        {
            throw new ArgumentException(
                "Probation end date cannot be earlier than probation start date.",
                nameof(probationEndDate));
        }

        if (probationStartDate.HasValue
            && probationReviewDueDate.HasValue
            && probationReviewDueDate.Value < probationStartDate.Value)
        {
            throw new ArgumentException(
                "Probation review due date cannot be earlier than probation start date.",
                nameof(probationReviewDueDate));
        }
    }

    private static void ValidateNotificationDays(int days, string parameterName)
    {
        if (days is < 1 or > 365)
        {
            throw new ArgumentException("Notification days must be between 1 and 365.", parameterName);
        }
    }

    private static string? NormalizeOptionalDisplayValue(string? value)
    {
        return string.IsNullOrWhiteSpace(value) ? null : value.Trim();
    }
}
