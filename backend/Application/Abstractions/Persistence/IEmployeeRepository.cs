using SMIT.HR.Application.Common.Models;
using SMIT.HR.Application.Employees.Common;
using SMIT.HR.Domain.Employees;
using SMIT.HR.Domain.Employees.Enums;

namespace SMIT.HR.Application.Abstractions.Persistence;

public interface IEmployeeRepository
{
    Task AddAsync(Employee employee, CancellationToken cancellationToken);

    Task<bool> ExistsByEmployeeNumberAsync(
        string employeeNumber,
        Guid? excludeEmployeeId,
        CancellationToken cancellationToken);

    Task<bool> ExistsByIdentityDocumentAsync(
        DocumentType documentType,
        string documentNumber,
        Guid? excludeEmployeeId,
        CancellationToken cancellationToken);

    Task<bool> ExistsByIdAsync(Guid employeeId, CancellationToken cancellationToken);

    Task<Employee?> GetByIdAsync(Guid employeeId, CancellationToken cancellationToken);

    Task<Employee?> GetByIdReadOnlyAsync(Guid employeeId, CancellationToken cancellationToken);

    Task<IReadOnlyDictionary<Guid, Employee>> GetByIdsReadOnlyAsync(
        IReadOnlyCollection<Guid> employeeIds,
        CancellationToken cancellationToken);

    Task<bool> WouldCreateManagerCycleAsync(
        Guid employeeId,
        Guid managerEmployeeId,
        CancellationToken cancellationToken);

    Task<PagedResult<Employee>> GetPagedAsync(EmployeeFilter filter, CancellationToken cancellationToken);
}
