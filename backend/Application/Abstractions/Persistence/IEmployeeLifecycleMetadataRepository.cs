using SMIT.HR.Domain.Employees.Lifecycle;

namespace SMIT.HR.Application.Abstractions.Persistence;

public interface IEmployeeLifecycleMetadataRepository
{
    Task AddAsync(EmployeeLifecycleMetadata metadata, CancellationToken cancellationToken);

    Task<EmployeeLifecycleMetadata?> GetByEmployeeIdAsync(Guid employeeId, CancellationToken cancellationToken);

    Task<EmployeeLifecycleMetadata?> GetByEmployeeIdReadOnlyAsync(Guid employeeId, CancellationToken cancellationToken);
}
