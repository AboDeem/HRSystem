using FluentValidation;
using SMIT.HR.Application.Abstractions.Messaging;
using SMIT.HR.Application.Abstractions.Persistence;
using SMIT.HR.Application.Attendance.Common;
using SMIT.HR.Application.Attendance.Dtos;
using SMIT.HR.Application.Common.Exceptions;

namespace SMIT.HR.Application.Attendance.WorkSchedules.Queries.GetWorkScheduleById;

public sealed record GetWorkScheduleByIdQuery(Guid WorkScheduleId) : IQuery<WorkScheduleDto>;

public sealed class GetWorkScheduleByIdQueryValidator : AbstractValidator<GetWorkScheduleByIdQuery>
{
    public GetWorkScheduleByIdQueryValidator()
    {
        RuleFor(x => x.WorkScheduleId).NotEmpty();
    }
}

public sealed class GetWorkScheduleByIdQueryHandler : IQueryHandler<GetWorkScheduleByIdQuery, WorkScheduleDto>
{
    private readonly IWorkScheduleRepository _scheduleRepository;

    public GetWorkScheduleByIdQueryHandler(IWorkScheduleRepository scheduleRepository)
    {
        _scheduleRepository = scheduleRepository;
    }

    public async Task<WorkScheduleDto> Handle(GetWorkScheduleByIdQuery request, CancellationToken cancellationToken)
    {
        var schedule = await _scheduleRepository.GetByIdReadOnlyAsync(request.WorkScheduleId, cancellationToken);
        if (schedule is null)
        {
            throw new NotFoundException($"Work schedule '{request.WorkScheduleId}' was not found.");
        }

        return schedule.ToDto();
    }
}
