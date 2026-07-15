using Microsoft.EntityFrameworkCore;
using SMIT.HR.Application.Abstractions.Persistence;
using SMIT.HR.Application.Common.Models;
using SMIT.HR.Application.Employees.Common;
using SMIT.HR.Domain.Employees.Documents;

namespace SMIT.HR.Infrastructure.Persistence.Repositories;

public sealed class EmployeeDocumentRepository : IEmployeeDocumentRepository
{
    private readonly HrDbContext _dbContext;

    public EmployeeDocumentRepository(HrDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task AddAsync(EmployeeDocument document, CancellationToken cancellationToken)
    {
        return _dbContext.EmployeeDocuments.AddAsync(document, cancellationToken).AsTask();
    }

    public Task<EmployeeDocument?> GetByIdForEmployeeAsync(
        Guid employeeId,
        Guid documentId,
        CancellationToken cancellationToken)
    {
        return _dbContext.EmployeeDocuments.SingleOrDefaultAsync(
            document => document.EmployeeId == employeeId && document.Id == documentId,
            cancellationToken);
    }

    public Task<EmployeeDocument?> GetByIdForEmployeeReadOnlyAsync(
        Guid employeeId,
        Guid documentId,
        CancellationToken cancellationToken)
    {
        return _dbContext.EmployeeDocuments
            .AsNoTracking()
            .SingleOrDefaultAsync(
                document => document.EmployeeId == employeeId && document.Id == documentId,
                cancellationToken);
    }

    public async Task<PagedResult<EmployeeDocument>> GetPagedAsync(
        EmployeeDocumentFilter filter,
        CancellationToken cancellationToken)
    {
        var query = _dbContext.EmployeeDocuments.AsNoTracking().AsQueryable();

        if (filter.EmployeeId.HasValue)
        {
            query = query.Where(document => document.EmployeeId == filter.EmployeeId.Value);
        }

        if (!filter.IncludeInactive)
        {
            query = query.Where(document => document.IsActive);
        }

        if (!string.IsNullOrWhiteSpace(filter.Search))
        {
            var searchTerm = filter.Search.Trim();
            query = query.Where(document =>
                document.ReferenceNumber.Contains(searchTerm)
                || (document.IssuingAuthority != null && document.IssuingAuthority.Contains(searchTerm))
                || (document.FileName != null && document.FileName.Contains(searchTerm))
                || (document.StorageReference != null && document.StorageReference.Contains(searchTerm)));
        }

        if (filter.DocumentType.HasValue)
        {
            query = query.Where(document => document.DocumentType == filter.DocumentType.Value);
        }

        if (filter.ExpiringBefore.HasValue)
        {
            query = query.Where(document =>
                document.ExpiryDate.HasValue && document.ExpiryDate.Value <= filter.ExpiringBefore.Value);
        }

        var totalCount = await query.CountAsync(cancellationToken);

        var documents = await query
            .OrderBy(document => document.ExpiryDate)
            .ThenBy(document => document.DocumentType)
            .ThenBy(document => document.ReferenceNumber)
            .Skip((filter.PageNumber - 1) * filter.PageSize)
            .Take(filter.PageSize)
            .ToListAsync(cancellationToken);

        return new PagedResult<EmployeeDocument>(documents, totalCount, filter.PageNumber, filter.PageSize);
    }
}
