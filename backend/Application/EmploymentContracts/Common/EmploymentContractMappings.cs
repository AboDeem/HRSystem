using SMIT.HR.Application.Common.Models;
using SMIT.HR.Application.EmploymentContracts.Dtos;
using SMIT.HR.Domain.EmploymentContracts;

namespace SMIT.HR.Application.EmploymentContracts.Common;

internal static class EmploymentContractMappings
{
    public static EmploymentContractDto ToDto(this EmploymentContract contract)
    {
        return new EmploymentContractDto(
            contract.Id,
            contract.EmployeeId,
            contract.ContractNumber,
            contract.ContractType,
            contract.StartDate,
            contract.EndDate,
            contract.BasicSalary,
            contract.HousingAllowance,
            contract.TransportationAllowance,
            contract.JobTitleId,
            contract.DepartmentId,
            contract.BranchId,
            contract.IsActive,
            contract.Notes,
            contract.CreatedAtUtc,
            contract.ModifiedAtUtc);
    }

    public static PagedResult<EmploymentContractDto> ToDtoResult(
        this PagedResult<EmploymentContract> pagedContracts)
    {
        return new PagedResult<EmploymentContractDto>(
            pagedContracts.Items.Select(ToDto).ToArray(),
            pagedContracts.TotalCount,
            pagedContracts.PageNumber,
            pagedContracts.PageSize);
    }
}
