using FluentValidation;
using SMIT.HR.Application.Abstractions.Messaging;
using SMIT.HR.Application.Abstractions.Persistence;
using SMIT.HR.Application.Attendance.Common;
using SMIT.HR.Application.Attendance.Dtos;
using SMIT.HR.Application.Common.Models;

namespace SMIT.HR.Application.Attendance.WorkSchedules.Queries.GetWorkSchedules;

public sealed record GetWorkSchedulesQuery(
    int PageNumber = 1,
    int PageSize = 20,
    string? Search = null,
    bool IncludeInactive = false) : IQuery<PagedResult<WorkScheduleDto>>;

public sealed class GetWorkSchedulesQueryValidator : AbstractValidator<GetWorkSchedulesQuery>
{
    public GetWorkSchedulesQueryValidator()
    {
        RuleFor(x => x.PageNumber).GreaterThan(0);
        RuleFor(x => x.PageSize).InclusiveBetween(1, 100);
        RuleFor(x => x.Search).MaximumLength(100).When(x => !string.IsNullOrWhiteSpace(x.Search));
    }
}

public sealed class GetWorkSchedulesQueryHandler
    : IQueryHandler<GetWorkSchedulesQuery, PagedResult<WorkScheduleDto>>
{
    private readonly IWorkScheduleRepository _scheduleRepository;

    public GetWorkSchedulesQueryHandler(IWorkScheduleRepository scheduleRepository)
    {
        _scheduleRepository = scheduleRepository;
    }

    public async Task<PagedResult<WorkScheduleDto>> Handle(
        GetWorkSchedulesQuery request,
        CancellationToken cancellationToken)
    {
        var filter = new WorkScheduleFilter(
            request.PageNumber,
            request.PageSize,
            request.Search,
            request.IncludeInactive);

        var schedules = await _scheduleRepository.GetPagedAsync(filter, cancellationToken);
        return schedules.ToDtoResult();
    }
}
