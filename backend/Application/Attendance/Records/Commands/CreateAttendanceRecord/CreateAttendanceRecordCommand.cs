using FluentValidation;
using SMIT.HR.Application.Abstractions.Messaging;
using SMIT.HR.Application.Abstractions.Persistence;
using SMIT.HR.Application.Attendance.Common;
using SMIT.HR.Application.Attendance.Dtos;
using SMIT.HR.Application.Common.Exceptions;
using SMIT.HR.Domain.Attendance;
using SMIT.HR.Domain.Attendance.Enums;

namespace SMIT.HR.Application.Attendance.Records.Commands.CreateAttendanceRecord;

public sealed record CreateAttendanceRecordCommand(
    Guid EmployeeId,
    DateOnly WorkDate,
    TimeOnly? CheckInTime,
    TimeOnly? CheckOutTime,
    AttendanceSourceType SourceType,
    AttendanceRecordStatus Status,
    Guid? ShiftId,
    Guid? WorkScheduleId,
    string? SourceReference,
    int OvertimeMinutes,
    string? Notes) : ICommand<AttendanceRecordDto>;

public sealed class CreateAttendanceRecordCommandValidator : AbstractValidator<CreateAttendanceRecordCommand>
{
    public CreateAttendanceRecordCommandValidator()
    {
        RuleFor(x => x.EmployeeId).NotEmpty();
        RuleFor(x => x.SourceType).IsInEnum();
        RuleFor(x => x.Status).IsInEnum();
        RuleFor(x => x.ShiftId).NotEqual(Guid.Empty).When(x => x.ShiftId.HasValue);
        RuleFor(x => x.WorkScheduleId).NotEqual(Guid.Empty).When(x => x.WorkScheduleId.HasValue);
        RuleFor(x => x.SourceReference).MaximumLength(200).When(x => !string.IsNullOrWhiteSpace(x.SourceReference));
        RuleFor(x => x.OvertimeMinutes).GreaterThanOrEqualTo(0);
        RuleFor(x => x.Notes).MaximumLength(1000).When(x => !string.IsNullOrWhiteSpace(x.Notes));
        RuleFor(x => x)
            .Must(x => !x.CheckInTime.HasValue
                       || !x.CheckOutTime.HasValue
                       || x.CheckOutTime.Value >= x.CheckInTime.Value)
            .WithMessage("Check-out time cannot be earlier than check-in time.");
    }
}

public sealed class CreateAttendanceRecordCommandHandler
    : ICommandHandler<CreateAttendanceRecordCommand, AttendanceRecordDto>
{
    private readonly IEmployeeRepository _employeeRepository;
    private readonly IShiftRepository _shiftRepository;
    private readonly IWorkScheduleRepository _scheduleRepository;
    private readonly IAttendanceRecordRepository _recordRepository;
    private readonly IUnitOfWork _unitOfWork;

    public CreateAttendanceRecordCommandHandler(
        IEmployeeRepository employeeRepository,
        IShiftRepository shiftRepository,
        IWorkScheduleRepository scheduleRepository,
        IAttendanceRecordRepository recordRepository,
        IUnitOfWork unitOfWork)
    {
        _employeeRepository = employeeRepository;
        _shiftRepository = shiftRepository;
        _scheduleRepository = scheduleRepository;
        _recordRepository = recordRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<AttendanceRecordDto> Handle(
        CreateAttendanceRecordCommand request,
        CancellationToken cancellationToken)
    {
        if (!await _employeeRepository.ExistsByIdAsync(request.EmployeeId, cancellationToken))
        {
            throw new NotFoundException($"Employee '{request.EmployeeId}' was not found.");
        }

        if (request.ShiftId.HasValue
            && await _shiftRepository.GetByIdReadOnlyAsync(request.ShiftId.Value, cancellationToken) is null)
        {
            throw new NotFoundException($"Shift '{request.ShiftId}' was not found.");
        }

        if (request.WorkScheduleId.HasValue
            && await _scheduleRepository.GetByIdReadOnlyAsync(request.WorkScheduleId.Value, cancellationToken) is null)
        {
            throw new NotFoundException($"Work schedule '{request.WorkScheduleId}' was not found.");
        }

        var record = AttendanceRecord.Create(
            request.EmployeeId,
            request.WorkDate,
            request.CheckInTime,
            request.CheckOutTime,
            request.SourceType,
            request.Status,
            request.ShiftId,
            request.WorkScheduleId,
            request.SourceReference,
            request.OvertimeMinutes,
            request.Notes);

        await _recordRepository.AddAsync(record, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return record.ToDto();
    }
}
