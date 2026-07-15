using FluentValidation;
using FluentValidation.Results;
using SMIT.HR.Application.Abstractions.Persistence;
using SMIT.HR.Application.Common.Exceptions;

namespace SMIT.HR.Application.EmploymentContracts.Common;

internal static class EmploymentContractReferenceValidator
{
    public static async Task ValidateAsync(
        Guid employeeId,
        Guid? departmentId,
        Guid? branchId,
        Guid? jobTitleId,
        IEmployeeRepository employeeRepository,
        IDepartmentRepository departmentRepository,
        IBranchRepository branchRepository,
        IJobTitleRepository jobTitleRepository,
        bool requireActiveOrganizationReferences,
        CancellationToken cancellationToken)
    {
        if (await employeeRepository.GetByIdReadOnlyAsync(employeeId, cancellationToken) is null)
        {
            throw new NotFoundException($"Employee '{employeeId}' was not found.");
        }

        if (departmentId.HasValue)
        {
            var department = await departmentRepository.GetByIdReadOnlyAsync(departmentId.Value, cancellationToken);
            if (department is null)
            {
                throw new NotFoundException($"Department '{departmentId}' was not found.");
            }

            if (requireActiveOrganizationReferences && !department.IsActive)
            {
                ThrowValidationException(nameof(departmentId), "Active contracts cannot reference an inactive department.");
            }
        }

        if (branchId.HasValue)
        {
            var branch = await branchRepository.GetByIdReadOnlyAsync(branchId.Value, cancellationToken);
            if (branch is null)
            {
                throw new NotFoundException($"Branch '{branchId}' was not found.");
            }

            if (requireActiveOrganizationReferences && !branch.IsActive)
            {
                ThrowValidationException(nameof(branchId), "Active contracts cannot reference an inactive branch.");
            }
        }

        if (jobTitleId.HasValue)
        {
            var jobTitle = await jobTitleRepository.GetByIdReadOnlyAsync(jobTitleId.Value, cancellationToken);
            if (jobTitle is null)
            {
                throw new NotFoundException($"Job title '{jobTitleId}' was not found.");
            }

            if (requireActiveOrganizationReferences && !jobTitle.IsActive)
            {
                ThrowValidationException(nameof(jobTitleId), "Active contracts cannot reference an inactive job title.");
            }
        }
    }

    private static void ThrowValidationException(string propertyName, string message)
    {
        throw new ValidationException(new[]
        {
            new ValidationFailure(propertyName, message)
        });
    }
}
