using FluentValidation;
using SMIT.HR.Application.Abstractions.Messaging;
using SMIT.HR.Application.Abstractions.Persistence;
using SMIT.HR.Application.Common.Models;
using SMIT.HR.Application.Organization.Common;
using SMIT.HR.Application.Organization.Dtos;

namespace SMIT.HR.Application.Organization.Departments.Queries.GetDepartments;

public sealed record GetDepartmentsQuery(
    int PageNumber = 1,
    int PageSize = 20,
    string? Search = null,
    bool IncludeInactive = false) : IQuery<PagedResult<DepartmentDto>>;

public sealed class GetDepartmentsQueryValidator : AbstractValidator<GetDepartmentsQuery>
{
    public GetDepartmentsQueryValidator()
    {
        RuleFor(x => x.PageNumber).GreaterThan(0);
        RuleFor(x => x.PageSize).InclusiveBetween(1, 100);
        RuleFor(x => x.Search).MaximumLength(100).When(x => !string.IsNullOrWhiteSpace(x.Search));
    }
}

public sealed class GetDepartmentsQueryHandler : IQueryHandler<GetDepartmentsQuery, PagedResult<DepartmentDto>>
{
    private readonly IDepartmentRepository _departmentRepository;

    public GetDepartmentsQueryHandler(IDepartmentRepository departmentRepository)
    {
        _departmentRepository = departmentRepository;
    }

    public async Task<PagedResult<DepartmentDto>> Handle(
        GetDepartmentsQuery request,
        CancellationToken cancellationToken)
    {
        var filter = new OrganizationFilter(
            request.PageNumber,
            request.PageSize,
            request.Search,
            request.IncludeInactive);

        var pagedDepartments = await _departmentRepository.GetPagedAsync(filter, cancellationToken);
        return pagedDepartments.ToDtoResult();
    }
}
