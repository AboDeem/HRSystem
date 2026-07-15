using Microsoft.EntityFrameworkCore;
using SMIT.HR.Application.Abstractions.Persistence;
using SMIT.HR.Application.Common.Models;
using SMIT.HR.Application.EmploymentContracts.Common;
using SMIT.HR.Domain.EmploymentContracts;

namespace SMIT.HR.Infrastructure.Persistence.Repositories;

public sealed class EmploymentContractRepository : IEmploymentContractRepository
{
    private readonly HrDbContext _dbContext;

    public EmploymentContractRepository(HrDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task AddAsync(EmploymentContract contract, CancellationToken cancellationToken)
    {
        return _dbContext.EmploymentContracts.AddAsync(contract, cancellationToken).AsTask();
    }

    public Task<bool> ExistsByContractNumberAsync(
        string contractNumber,
        Guid? excludeContractId,
        CancellationToken cancellationToken)
    {
        var normalizedContractNumber = Normalize(contractNumber);

        return _dbContext.EmploymentContracts.AnyAsync(
            contract => contract.ContractNumber == normalizedContractNumber
                        && (!excludeContractId.HasValue || contract.Id != excludeContractId.Value),
            cancellationToken);
    }

    public Task<bool> HasActiveOverlapAsync(
        Guid employeeId,
        DateOnly startDate,
        DateOnly? endDate,
        Guid? excludeContractId,
        CancellationToken cancellationToken)
    {
        return _dbContext.EmploymentContracts
            .AsNoTracking()
            .AnyAsync(
                contract => contract.EmployeeId == employeeId
                            && contract.IsActive
                            && (!excludeContractId.HasValue || contract.Id != excludeContractId.Value)
                            && (!endDate.HasValue || contract.StartDate <= endDate.Value)
                            && (!contract.EndDate.HasValue || contract.EndDate.Value >= startDate),
                cancellationToken);
    }

    public Task<EmploymentContract?> GetByIdAsync(Guid contractId, CancellationToken cancellationToken)
    {
        return _dbContext.EmploymentContracts.SingleOrDefaultAsync(
            contract => contract.Id == contractId,
            cancellationToken);
    }

    public Task<EmploymentContract?> GetByIdReadOnlyAsync(Guid contractId, CancellationToken cancellationToken)
    {
        return _dbContext.EmploymentContracts
            .AsNoTracking()
            .SingleOrDefaultAsync(contract => contract.Id == contractId, cancellationToken);
    }

    public async Task<PagedResult<EmploymentContract>> GetPagedAsync(
        EmploymentContractFilter filter,
        CancellationToken cancellationToken)
    {
        var query = _dbContext.EmploymentContracts.AsNoTracking().AsQueryable();

        if (!filter.IncludeInactive)
        {
            query = query.Where(contract => contract.IsActive);
        }

        if (filter.EmployeeId.HasValue)
        {
            query = query.Where(contract => contract.EmployeeId == filter.EmployeeId.Value);
        }

        if (!string.IsNullOrWhiteSpace(filter.Search))
        {
            var searchTerm = filter.Search.Trim();
            query = query.Where(contract =>
                contract.ContractNumber.Contains(searchTerm)
                || (contract.Notes != null && contract.Notes.Contains(searchTerm)));
        }

        var totalCount = await query.CountAsync(cancellationToken);

        var contracts = await query
            .OrderByDescending(contract => contract.StartDate)
            .ThenBy(contract => contract.ContractNumber)
            .Skip((filter.PageNumber - 1) * filter.PageSize)
            .Take(filter.PageSize)
            .ToListAsync(cancellationToken);

        return new PagedResult<EmploymentContract>(
            contracts,
            totalCount,
            filter.PageNumber,
            filter.PageSize);
    }

    private static string Normalize(string value)
    {
        return value.Trim().ToUpperInvariant();
    }
}
