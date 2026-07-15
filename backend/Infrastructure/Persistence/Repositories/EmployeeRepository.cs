using Microsoft.EntityFrameworkCore;
using SMIT.HR.Application.Abstractions.Persistence;
using SMIT.HR.Application.Common.Models;
using SMIT.HR.Application.Employees.Common;
using SMIT.HR.Domain.Employees;
using SMIT.HR.Domain.Employees.Enums;

namespace SMIT.HR.Infrastructure.Persistence.Repositories;

public sealed class EmployeeRepository : IEmployeeRepository
{
    private readonly HrDbContext _dbContext;

    public EmployeeRepository(HrDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task AddAsync(Employee employee, CancellationToken cancellationToken)
    {
        return _dbContext.Employees.AddAsync(employee, cancellationToken).AsTask();
    }

    public Task<bool> ExistsByEmployeeNumberAsync(
        string employeeNumber,
        Guid? excludeEmployeeId,
        CancellationToken cancellationToken)
    {
        var normalizedEmployeeNumber = Normalize(employeeNumber);

        return _dbContext.Employees.AnyAsync(
            employee => employee.EmployeeNumber == normalizedEmployeeNumber
                        && (!excludeEmployeeId.HasValue || employee.Id != excludeEmployeeId.Value),
            cancellationToken);
    }

    public Task<bool> ExistsByIdentityDocumentAsync(
        DocumentType documentType,
        string documentNumber,
        Guid? excludeEmployeeId,
        CancellationToken cancellationToken)
    {
        var normalizedDocumentNumber = Normalize(documentNumber);

        return _dbContext.Employees.AnyAsync(
            employee => employee.IdentityDocument.DocumentType == documentType
                        && employee.IdentityDocument.Number == normalizedDocumentNumber
                        && (!excludeEmployeeId.HasValue || employee.Id != excludeEmployeeId.Value),
            cancellationToken);
    }

    public Task<bool> ExistsByIdAsync(Guid employeeId, CancellationToken cancellationToken)
    {
        return _dbContext.Employees.AnyAsync(employee => employee.Id == employeeId, cancellationToken);
    }

    public Task<Employee?> GetByIdAsync(Guid employeeId, CancellationToken cancellationToken)
    {
        return _dbContext.Employees.SingleOrDefaultAsync(employee => employee.Id == employeeId, cancellationToken);
    }

    public Task<Employee?> GetByIdReadOnlyAsync(Guid employeeId, CancellationToken cancellationToken)
    {
        return _dbContext.Employees
            .AsNoTracking()
            .SingleOrDefaultAsync(employee => employee.Id == employeeId, cancellationToken);
    }

    public async Task<IReadOnlyDictionary<Guid, Employee>> GetByIdsReadOnlyAsync(
        IReadOnlyCollection<Guid> employeeIds,
        CancellationToken cancellationToken)
    {
        if (employeeIds.Count == 0)
        {
            return new Dictionary<Guid, Employee>();
        }

        var employees = await _dbContext.Employees
            .AsNoTracking()
            .Where(employee => employeeIds.Contains(employee.Id))
            .ToListAsync(cancellationToken);

        return employees.ToDictionary(employee => employee.Id);
    }

    public async Task<bool> WouldCreateManagerCycleAsync(
        Guid employeeId,
        Guid managerEmployeeId,
        CancellationToken cancellationToken)
    {
        var visited = new HashSet<Guid>();
        var currentManagerId = managerEmployeeId;

        for (var depth = 0; depth < 100; depth++)
        {
            if (currentManagerId == employeeId)
            {
                return true;
            }

            if (!visited.Add(currentManagerId))
            {
                return true;
            }

            var nextManagerId = await _dbContext.Employees
                .AsNoTracking()
                .Where(employee => employee.Id == currentManagerId)
                .Select(employee => employee.ManagerEmployeeId)
                .SingleOrDefaultAsync(cancellationToken);

            if (!nextManagerId.HasValue)
            {
                return false;
            }

            currentManagerId = nextManagerId.Value;
        }

        return true;
    }

    public async Task<PagedResult<Employee>> GetPagedAsync(EmployeeFilter filter, CancellationToken cancellationToken)
    {
        var query = _dbContext.Employees.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(filter.Search))
        {
            var searchTerm = filter.Search.Trim();
            query = query.Where(employee =>
                employee.EmployeeNumber.Contains(searchTerm)
                || employee.FullName.English.Contains(searchTerm)
                || employee.FullName.Arabic.Contains(searchTerm)
                || employee.WorkEmail.Contains(searchTerm)
                || employee.MobileNumber.Contains(searchTerm));
        }

        if (!string.IsNullOrWhiteSpace(filter.DepartmentCode))
        {
            var departmentCode = Normalize(filter.DepartmentCode);
            query = query.Where(employee => employee.DepartmentCode == departmentCode);
        }

        if (filter.Status.HasValue)
        {
            query = query.Where(employee => employee.Status == filter.Status.Value);
        }

        var totalCount = await query.CountAsync(cancellationToken);

        var employees = await query
            .OrderBy(employee => employee.EmployeeNumber)
            .Skip((filter.PageNumber - 1) * filter.PageSize)
            .Take(filter.PageSize)
            .ToListAsync(cancellationToken);

        return new PagedResult<Employee>(employees, totalCount, filter.PageNumber, filter.PageSize);
    }

    private static string Normalize(string value)
    {
        return value.Trim().ToUpperInvariant();
    }
}
