using SMIT.HR.Domain.EmploymentContracts.Enums;

namespace SMIT.HR.Application.EmploymentContracts.Dtos;

public sealed record EmploymentContractDto(
    Guid Id,
    Guid EmployeeId,
    string ContractNumber,
    ContractType ContractType,
    DateOnly StartDate,
    DateOnly? EndDate,
    decimal BasicSalary,
    decimal HousingAllowance,
    decimal TransportationAllowance,
    Guid? JobTitleId,
    Guid? DepartmentId,
    Guid? BranchId,
    bool IsActive,
    string? Notes,
    DateTime CreatedAtUtc,
    DateTime? ModifiedAtUtc);
