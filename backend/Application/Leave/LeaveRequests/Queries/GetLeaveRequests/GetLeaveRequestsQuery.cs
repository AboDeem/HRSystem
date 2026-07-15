using FluentValidation;
using SMIT.HR.Application.Abstractions.Messaging;
using SMIT.HR.Application.Abstractions.Persistence;
using SMIT.HR.Application.Common.Models;
using SMIT.HR.Application.Leave.Common;
using SMIT.HR.Application.Leave.Dtos;
using SMIT.HR.Domain.Leave.Enums;

namespace SMIT.HR.Application.Leave.LeaveRequests.Queries.GetLeaveRequests;

public sealed record GetLeaveRequestsQuery(
    int PageNumber = 1,
    int PageSize = 20,
    Guid? EmployeeId = null,
    Guid? LeaveTypeId = null,
    LeaveRequestStatus? Status = null) : IQuery<PagedResult<LeaveRequestDto>>;

public sealed class GetLeaveRequestsQueryValidator : AbstractValidator<GetLeaveRequestsQuery>
{
    public GetLeaveRequestsQueryValidator()
    {
        RuleFor(x => x.PageNumber).GreaterThan(0);
        RuleFor(x => x.PageSize).InclusiveBetween(1, 100);
        RuleFor(x => x.Status).IsInEnum().When(x => x.Status.HasValue);
    }
}

public sealed class GetLeaveRequestsQueryHandler : IQueryHandler<GetLeaveRequestsQuery, PagedResult<LeaveRequestDto>>
{
    private readonly ILeaveRequestRepository _leaveRequestRepository;

    public GetLeaveRequestsQueryHandler(ILeaveRequestRepository leaveRequestRepository)
    {
        _leaveRequestRepository = leaveRequestRepository;
    }

    public async Task<PagedResult<LeaveRequestDto>> Handle(GetLeaveRequestsQuery request, CancellationToken cancellationToken)
    {
        var result = await _leaveRequestRepository.GetPagedAsync(
            new LeaveRequestFilter(request.PageNumber, request.PageSize, request.EmployeeId, request.LeaveTypeId, request.Status),
            cancellationToken);

        return result.ToDtoResult();
    }
}
