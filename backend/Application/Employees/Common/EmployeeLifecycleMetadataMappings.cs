using SMIT.HR.Application.Employees.Dtos;
using SMIT.HR.Domain.Employees.Lifecycle;

namespace SMIT.HR.Application.Employees.Common;

internal static class EmployeeLifecycleMetadataMappings
{
    public static EmployeeLifecycleMetadataDto ToDto(this EmployeeLifecycleMetadata metadata)
    {
        return new EmployeeLifecycleMetadataDto(
            metadata.Id,
            metadata.EmployeeId,
            metadata.OnboardingStatus,
            metadata.OffboardingStatus,
            metadata.IsProbationTrackingEnabled,
            metadata.ProbationStartDate,
            metadata.ProbationEndDate,
            metadata.ProbationReviewDueDate,
            metadata.IsContractExpiryTrackingEnabled,
            metadata.ContractExpiryNotificationDays,
            metadata.IsDocumentExpiryTrackingEnabled,
            metadata.DocumentExpiryNotificationDays,
            metadata.Notes,
            metadata.CreatedAtUtc,
            metadata.ModifiedAtUtc);
    }
}
