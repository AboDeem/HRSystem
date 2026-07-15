using SMIT.HR.Domain.EmploymentContracts.Enums;

namespace SMIT.HR.API.Contracts.EmploymentContracts;

public sealed class CreateEmploymentContractRequest
{
    public Guid EmployeeId { get; init; }

    public string ContractNumber { get; init; } = string.Empty;

    public ContractType ContractType { get; init; }

    public DateOnly StartDate { get; init; }

    public DateOnly? EndDate { get; init; }

    public decimal BasicSalary { get; init; }

    public decimal HousingAllowance { get; init; }

    public decimal TransportationAllowance { get; init; }

    public Guid? JobTitleId { get; init; }

    public Guid? DepartmentId { get; init; }

    public Guid? BranchId { get; init; }

    public string? Notes { get; init; }
}
