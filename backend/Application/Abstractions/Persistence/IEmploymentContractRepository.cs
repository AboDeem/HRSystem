using SMIT.HR.Application.Common.Models;
using SMIT.HR.Application.EmploymentContracts.Common;
using SMIT.HR.Domain.EmploymentContracts;

namespace SMIT.HR.Application.Abstractions.Persistence;

public interface IEmploymentContractRepository
{
    Task AddAsync(EmploymentContract contract, CancellationToken cancellationToken);

    Task<bool> ExistsByContractNumberAsync(
        string contractNumber,
        Guid? excludeContractId,
        CancellationToken cancellationToken);

    Task<bool> HasActiveOverlapAsync(
        Guid employeeId,
        DateOnly startDate,
        DateOnly? endDate,
        Guid? excludeContractId,
        CancellationToken cancellationToken);

    Task<EmploymentContract?> GetByIdAsync(Guid contractId, CancellationToken cancellationToken);

    Task<EmploymentContract?> GetByIdReadOnlyAsync(Guid contractId, CancellationToken cancellationToken);

    Task<PagedResult<EmploymentContract>> GetPagedAsync(
        EmploymentContractFilter filter,
        CancellationToken cancellationToken);
}
