using FluentValidation;
using SMIT.HR.Application.Abstractions.Messaging;
using SMIT.HR.Application.Abstractions.Persistence;
using SMIT.HR.Application.Common.Models;
using SMIT.HR.Application.Payroll.Common;
using SMIT.HR.Application.Payroll.Dtos;

namespace SMIT.HR.Application.Payroll.PayrollGroups.Queries.GetPayrollGroups;

public sealed record GetPayrollGroupsQuery(
    int PageNumber = 1,
    int PageSize = 20,
    string? Search = null,
    bool IncludeInactive = false) : IQuery<PagedResult<PayrollGroupDto>>;

public sealed class GetPayrollGroupsQueryValidator : AbstractValidator<GetPayrollGroupsQuery>
{
    public GetPayrollGroupsQueryValidator()
    {
        RuleFor(x => x.PageNumber).GreaterThan(0);
        RuleFor(x => x.PageSize).InclusiveBetween(1, 100);
        RuleFor(x => x.Search).MaximumLength(100).When(x => !string.IsNullOrWhiteSpace(x.Search));
    }
}

public sealed class GetPayrollGroupsQueryHandler
    : IQueryHandler<GetPayrollGroupsQuery, PagedResult<PayrollGroupDto>>
{
    private readonly IPayrollGroupRepository _groupRepository;

    public GetPayrollGroupsQueryHandler(IPayrollGroupRepository groupRepository)
    {
        _groupRepository = groupRepository;
    }

    public async Task<PagedResult<PayrollGroupDto>> Handle(
        GetPayrollGroupsQuery request,
        CancellationToken cancellationToken)
    {
        var filter = new PayrollGroupFilter(
            request.PageNumber,
            request.PageSize,
            request.Search,
            request.IncludeInactive);

        var groups = await _groupRepository.GetPagedAsync(filter, cancellationToken);
        return groups.ToDtoResult();
    }
}
