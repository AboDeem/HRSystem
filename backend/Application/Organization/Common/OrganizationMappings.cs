using SMIT.HR.Application.Common.Models;
using SMIT.HR.Application.Organization.Dtos;
using SMIT.HR.Domain.Organization;

namespace SMIT.HR.Application.Organization.Common;

internal static class OrganizationMappings
{
    public static DepartmentDto ToDto(this Department department)
    {
        return new DepartmentDto(
            department.Id,
            department.Code,
            department.NameEnglish,
            department.NameArabic,
            department.Description,
            department.IsActive,
            department.CreatedAtUtc,
            department.ModifiedAtUtc);
    }

    public static BranchDto ToDto(this Branch branch)
    {
        return new BranchDto(
            branch.Id,
            branch.Code,
            branch.NameEnglish,
            branch.NameArabic,
            branch.City,
            branch.Address,
            branch.IsActive,
            branch.CreatedAtUtc,
            branch.ModifiedAtUtc);
    }

    public static JobTitleDto ToDto(this JobTitle jobTitle)
    {
        return new JobTitleDto(
            jobTitle.Id,
            jobTitle.Code,
            jobTitle.NameEnglish,
            jobTitle.NameArabic,
            jobTitle.Description,
            jobTitle.IsActive,
            jobTitle.CreatedAtUtc,
            jobTitle.ModifiedAtUtc);
    }

    public static PagedResult<DepartmentDto> ToDtoResult(this PagedResult<Department> pagedDepartments)
    {
        return new PagedResult<DepartmentDto>(
            pagedDepartments.Items.Select(ToDto).ToArray(),
            pagedDepartments.TotalCount,
            pagedDepartments.PageNumber,
            pagedDepartments.PageSize);
    }

    public static PagedResult<BranchDto> ToDtoResult(this PagedResult<Branch> pagedBranches)
    {
        return new PagedResult<BranchDto>(
            pagedBranches.Items.Select(ToDto).ToArray(),
            pagedBranches.TotalCount,
            pagedBranches.PageNumber,
            pagedBranches.PageSize);
    }

    public static PagedResult<JobTitleDto> ToDtoResult(this PagedResult<JobTitle> pagedJobTitles)
    {
        return new PagedResult<JobTitleDto>(
            pagedJobTitles.Items.Select(ToDto).ToArray(),
            pagedJobTitles.TotalCount,
            pagedJobTitles.PageNumber,
            pagedJobTitles.PageSize);
    }
}
