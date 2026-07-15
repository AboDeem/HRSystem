using FluentValidation;
using SMIT.HR.Application.Abstractions.Messaging;
using SMIT.HR.Application.Abstractions.Persistence;
using SMIT.HR.Application.Common.Models;
using SMIT.HR.Application.Employees.Common;
using SMIT.HR.Application.Employees.Dtos;
using SMIT.HR.Domain.Employees.Enums;

namespace SMIT.HR.Application.Employees.Queries.GetEmployees;

public sealed record GetEmployeesQuery(
    int PageNumber = 1,
    int PageSize = 20,
    string? Search = null,
    string? DepartmentCode = null,
    EmploymentStatus? Status = null) : IQuery<PagedResult<EmployeeListItemDto>>;

public sealed class GetEmployeesQueryValidator : AbstractValidator<GetEmployeesQuery>
{
    public GetEmployeesQueryValidator()
    {
        RuleFor(x => x.PageNumber).GreaterThan(0);
        RuleFor(x => x.PageSize).InclusiveBetween(1, 100);
        RuleFor(x => x.Search)
            .MinimumLength(2)
            .WithMessage("Search must be at least 2 characters.")
            .MaximumLength(100)
            .When(x => !string.IsNullOrWhiteSpace(x.Search));
        RuleFor(x => x.DepartmentCode).MaximumLength(20).When(x => !string.IsNullOrWhiteSpace(x.DepartmentCode));
        RuleFor(x => x.Status).IsInEnum().When(x => x.Status.HasValue);
    }
}

public sealed class GetEmployeesQueryHandler : IQueryHandler<GetEmployeesQuery, PagedResult<EmployeeListItemDto>>
{
    private readonly IEmployeeRepository _employeeRepository;

    public GetEmployeesQueryHandler(IEmployeeRepository employeeRepository)
    {
        _employeeRepository = employeeRepository;
    }

    public async Task<PagedResult<EmployeeListItemDto>> Handle(
        GetEmployeesQuery request,
        CancellationToken cancellationToken)
    {
        var filter = new EmployeeFilter(
            request.PageNumber,
            request.PageSize,
            request.Search,
            request.DepartmentCode,
            request.Status);

        var pagedEmployees = await _employeeRepository.GetPagedAsync(filter, cancellationToken);
        return pagedEmployees.ToListItemResult();
    }
}
