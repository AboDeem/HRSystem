using SMIT.HR.Application.Common.Models;
using SMIT.HR.Application.Employees.Common;
using SMIT.HR.Domain.Employees.Documents;

namespace SMIT.HR.Application.Abstractions.Persistence;

public interface IEmployeeDocumentRepository
{
    Task AddAsync(EmployeeDocument document, CancellationToken cancellationToken);

    Task<EmployeeDocument?> GetByIdForEmployeeAsync(
        Guid employeeId,
        Guid documentId,
        CancellationToken cancellationToken);

    Task<EmployeeDocument?> GetByIdForEmployeeReadOnlyAsync(
        Guid employeeId,
        Guid documentId,
        CancellationToken cancellationToken);

    Task<PagedResult<EmployeeDocument>> GetPagedAsync(
        EmployeeDocumentFilter filter,
        CancellationToken cancellationToken);
}
