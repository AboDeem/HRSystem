using FluentValidation;
using SMIT.HR.Application.Abstractions.Messaging;
using SMIT.HR.Application.Abstractions.Persistence;
using SMIT.HR.Application.Attendance.Common;
using SMIT.HR.Application.Attendance.Dtos;
using SMIT.HR.Application.Common.Exceptions;
using SMIT.HR.Domain.Attendance;

namespace SMIT.HR.Application.Attendance.WorkSchedules.Commands.CreateWorkSchedule;

public sealed record CreateWorkScheduleCommand(
    string Code,
    string NameEnglish,
    string NameArabic,
    Guid ShiftId,
    decimal ExpectedDailyHours,
    bool IsFlexible,
    DateOnly EffectiveFrom,
    DateOnly? EffectiveTo,
    string? Description,
    IReadOnlyCollection<DayOfWeek> RestDays) : ICommand<WorkScheduleDto>;

public sealed class CreateWorkScheduleCommandValidator : AbstractValidator<CreateWorkScheduleCommand>
{
    public CreateWorkScheduleCommandValidator()
    {
        RuleFor(x => x.Code).NotEmpty().MaximumLength(30);
        RuleFor(x => x.NameEnglish).NotEmpty().MaximumLength(150);
        RuleFor(x => x.NameArabic).NotEmpty().MaximumLength(150);
        RuleFor(x => x.ShiftId).NotEmpty();
        RuleFor(x => x.ExpectedDailyHours).GreaterThan(0).LessThanOrEqualTo(24);
        RuleFor(x => x.EffectiveTo).GreaterThanOrEqualTo(x => x.EffectiveFrom).When(x => x.EffectiveTo.HasValue);
        RuleFor(x => x.Description).MaximumLength(500).When(x => !string.IsNullOrWhiteSpace(x.Description));
        RuleFor(x => x.RestDays)
            .Must(restDays => restDays.Distinct().Count() == restDays.Count)
            .WithMessage("Rest days must be unique.");
    }
}

public sealed class CreateWorkScheduleCommandHandler
    : ICommandHandler<CreateWorkScheduleCommand, WorkScheduleDto>
{
    private readonly IWorkScheduleRepository _scheduleRepository;
    private readonly IShiftRepository _shiftRepository;
    private readonly IUnitOfWork _unitOfWork;

    public CreateWorkScheduleCommandHandler(
        IWorkScheduleRepository scheduleRepository,
        IShiftRepository shiftRepository,
        IUnitOfWork unitOfWork)
    {
        _scheduleRepository = scheduleRepository;
        _shiftRepository = shiftRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<WorkScheduleDto> Handle(CreateWorkScheduleCommand request, CancellationToken cancellationToken)
    {
        if (await _scheduleRepository.ExistsByCodeAsync(request.Code, null, cancellationToken))
        {
            throw new ConflictException($"Work schedule code '{request.Code}' already exists.");
        }

        if (await _shiftRepository.GetByIdReadOnlyAsync(request.ShiftId, cancellationToken) is null)
        {
            throw new NotFoundException($"Shift '{request.ShiftId}' was not found.");
        }

        var schedule = WorkSchedule.Create(
            request.Code,
            request.NameEnglish,
            request.NameArabic,
            request.ShiftId,
            request.ExpectedDailyHours,
            request.IsFlexible,
            request.EffectiveFrom,
            request.EffectiveTo,
            request.Description,
            request.RestDays);

        await _scheduleRepository.AddAsync(schedule, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return schedule.ToDto();
    }
}
