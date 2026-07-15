using FluentValidation;
using SMIT.HR.Application.Abstractions.Messaging;
using SMIT.HR.Application.Abstractions.Persistence;
using SMIT.HR.Application.Attendance.Common;
using SMIT.HR.Application.Attendance.Dtos;
using SMIT.HR.Application.Common.Models;

namespace SMIT.HR.Application.Attendance.Shifts.Queries.GetShifts;

public sealed record GetShiftsQuery(
    int PageNumber = 1,
    int PageSize = 20,
    string? Search = null,
    bool IncludeInactive = false) : IQuery<PagedResult<ShiftDto>>;

public sealed class GetShiftsQueryValidator : AbstractValidator<GetShiftsQuery>
{
    public GetShiftsQueryValidator()
    {
        RuleFor(x => x.PageNumber).GreaterThan(0);
        RuleFor(x => x.PageSize).InclusiveBetween(1, 100);
        RuleFor(x => x.Search).MaximumLength(100).When(x => !string.IsNullOrWhiteSpace(x.Search));
    }
}

public sealed class GetShiftsQueryHandler : IQueryHandler<GetShiftsQuery, PagedResult<ShiftDto>>
{
    private readonly IShiftRepository _shiftRepository;

    public GetShiftsQueryHandler(IShiftRepository shiftRepository)
    {
        _shiftRepository = shiftRepository;
    }

    public async Task<PagedResult<ShiftDto>> Handle(GetShiftsQuery request, CancellationToken cancellationToken)
    {
        var filter = new ShiftFilter(
            request.PageNumber,
            request.PageSize,
            request.Search,
            request.IncludeInactive);

        var shifts = await _shiftRepository.GetPagedAsync(filter, cancellationToken);
        return shifts.ToDtoResult();
    }
}
