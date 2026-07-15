using FluentValidation;
using SMIT.HR.Application.Abstractions.Messaging;
using SMIT.HR.Application.Abstractions.Persistence;
using SMIT.HR.Application.Common.Models;
using SMIT.HR.Application.Leave.Common;
using SMIT.HR.Application.Leave.Dtos;
using SMIT.HR.Domain.Leave.Enums;

namespace SMIT.HR.Application.Leave.LeaveTypes.Queries.GetLeaveTypes;

public sealed record GetLeaveTypesQuery(
    int PageNumber = 1,
    int PageSize = 20,
    string? Search = null,
    LeaveCategory? Category = null,
    bool IncludeInactive = false) : IQuery<PagedResult<LeaveTypeDto>>;

public sealed class GetLeaveTypesQueryValidator : AbstractValidator<GetLeaveTypesQuery>
{
    public GetLeaveTypesQueryValidator()
    {
        RuleFor(x => x.PageNumber).GreaterThan(0);
        RuleFor(x => x.PageSize).InclusiveBetween(1, 100);
        RuleFor(x => x.Search).MaximumLength(100).When(x => !string.IsNullOrWhiteSpace(x.Search));
        RuleFor(x => x.Category).IsInEnum().When(x => x.Category.HasValue);
    }
}

public sealed class GetLeaveTypesQueryHandler : IQueryHandler<GetLeaveTypesQuery, PagedResult<LeaveTypeDto>>
{
    private readonly ILeaveTypeRepository _leaveTypeRepository;

    public GetLeaveTypesQueryHandler(ILeaveTypeRepository leaveTypeRepository)
    {
        _leaveTypeRepository = leaveTypeRepository;
    }

    public async Task<PagedResult<LeaveTypeDto>> Handle(GetLeaveTypesQuery request, CancellationToken cancellationToken)
    {
        var result = await _leaveTypeRepository.GetPagedAsync(
            new LeaveTypeFilter(request.PageNumber, request.PageSize, request.Search, request.Category, request.IncludeInactive),
            cancellationToken);

        return result.ToDtoResult();
    }
}
