using FluentValidation;
using SMIT.HR.Application.Abstractions.Messaging;
using SMIT.HR.Application.Abstractions.Persistence;
using SMIT.HR.Application.Common.Models;
using SMIT.HR.Application.Leave.Common;
using SMIT.HR.Application.Leave.Dtos;

namespace SMIT.HR.Application.Leave.LeaveBalances.Queries.GetLeaveBalances;

public sealed record GetLeaveBalancesQuery(
    int PageNumber = 1,
    int PageSize = 20,
    Guid? EmployeeId = null,
    Guid? LeaveTypeId = null,
    int? Year = null) : IQuery<PagedResult<LeaveBalanceDto>>;

public sealed class GetLeaveBalancesQueryValidator : AbstractValidator<GetLeaveBalancesQuery>
{
    public GetLeaveBalancesQueryValidator()
    {
        RuleFor(x => x.PageNumber).GreaterThan(0);
        RuleFor(x => x.PageSize).InclusiveBetween(1, 100);
        RuleFor(x => x.Year).InclusiveBetween(2000, 2100).When(x => x.Year.HasValue);
    }
}

public sealed class GetLeaveBalancesQueryHandler : IQueryHandler<GetLeaveBalancesQuery, PagedResult<LeaveBalanceDto>>
{
    private readonly ILeaveBalanceRepository _leaveBalanceRepository;

    public GetLeaveBalancesQueryHandler(ILeaveBalanceRepository leaveBalanceRepository)
    {
        _leaveBalanceRepository = leaveBalanceRepository;
    }

    public async Task<PagedResult<LeaveBalanceDto>> Handle(GetLeaveBalancesQuery request, CancellationToken cancellationToken)
    {
        var result = await _leaveBalanceRepository.GetPagedAsync(
            new LeaveBalanceFilter(request.PageNumber, request.PageSize, request.EmployeeId, request.LeaveTypeId, request.Year),
            cancellationToken);

        return result.ToDtoResult();
    }
}
