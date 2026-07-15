using Microsoft.EntityFrameworkCore;
using SMIT.HR.Application.Abstractions.Persistence;
using SMIT.HR.Domain.Employees.Lifecycle;

namespace SMIT.HR.Infrastructure.Persistence.Repositories;

public sealed class EmployeeLifecycleMetadataRepository : IEmployeeLifecycleMetadataRepository
{
    private readonly HrDbContext _dbContext;

    public EmployeeLifecycleMetadataRepository(HrDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task AddAsync(EmployeeLifecycleMetadata metadata, CancellationToken cancellationToken)
    {
        return _dbContext.EmployeeLifecycleMetadata.AddAsync(metadata, cancellationToken).AsTask();
    }

    public Task<EmployeeLifecycleMetadata?> GetByEmployeeIdAsync(
        Guid employeeId,
        CancellationToken cancellationToken)
    {
        return _dbContext.EmployeeLifecycleMetadata.SingleOrDefaultAsync(
            metadata => metadata.EmployeeId == employeeId,
            cancellationToken);
    }

    public Task<EmployeeLifecycleMetadata?> GetByEmployeeIdReadOnlyAsync(
        Guid employeeId,
        CancellationToken cancellationToken)
    {
        return _dbContext.EmployeeLifecycleMetadata
            .AsNoTracking()
            .SingleOrDefaultAsync(metadata => metadata.EmployeeId == employeeId, cancellationToken);
    }
}
