using SMIT.HR.Application.Common.Models;
using SMIT.HR.Application.Payroll.Dtos;
using SMIT.HR.Domain.Payroll;

namespace SMIT.HR.Application.Payroll.Common;

internal static class PayrollCoreMappings
{
    public static PayrollGroupDto ToDto(this PayrollGroup group)
    {
        return new PayrollGroupDto(
            group.Id,
            group.Code,
            group.NameEnglish,
            group.NameArabic,
            group.Description,
            group.IsActive,
            group.CreatedAtUtc,
            group.ModifiedAtUtc);
    }

    public static SalaryComponentDto ToDto(this SalaryComponent component)
    {
        return new SalaryComponentDto(
            component.Id,
            component.Code,
            component.NameEnglish,
            component.NameArabic,
            component.Type,
            component.Category,
            component.IsFixed,
            component.DefaultAmount,
            component.Description,
            component.IsActive,
            component.CreatedAtUtc,
            component.ModifiedAtUtc);
    }

    public static EmployeeSalaryPackageDto ToDto(this EmployeeSalaryPackage package)
    {
        return new EmployeeSalaryPackageDto(
            package.Id,
            package.EmployeeId,
            package.PayrollGroupId,
            package.EffectiveFrom,
            package.EffectiveTo,
            package.IsActive,
            package.Notes,
            package.Components
                .Select(component => new EmployeeSalaryPackageComponentDto(
                    component.Id,
                    component.SalaryComponentId,
                    component.Amount))
                .ToArray(),
            package.CreatedAtUtc,
            package.ModifiedAtUtc);
    }

    public static PagedResult<PayrollGroupDto> ToDtoResult(this PagedResult<PayrollGroup> pagedGroups)
    {
        return new PagedResult<PayrollGroupDto>(
            pagedGroups.Items.Select(ToDto).ToArray(),
            pagedGroups.TotalCount,
            pagedGroups.PageNumber,
            pagedGroups.PageSize);
    }

    public static PagedResult<SalaryComponentDto> ToDtoResult(this PagedResult<SalaryComponent> pagedComponents)
    {
        return new PagedResult<SalaryComponentDto>(
            pagedComponents.Items.Select(ToDto).ToArray(),
            pagedComponents.TotalCount,
            pagedComponents.PageNumber,
            pagedComponents.PageSize);
    }

    public static PagedResult<EmployeeSalaryPackageDto> ToDtoResult(
        this PagedResult<EmployeeSalaryPackage> pagedPackages)
    {
        return new PagedResult<EmployeeSalaryPackageDto>(
            pagedPackages.Items.Select(ToDto).ToArray(),
            pagedPackages.TotalCount,
            pagedPackages.PageNumber,
            pagedPackages.PageSize);
    }
}
