using FluentValidation;
using SMIT.HR.Application.Abstractions.Messaging;
using SMIT.HR.Application.Abstractions.Persistence;
using SMIT.HR.Application.Attendance.Common;
using SMIT.HR.Application.Attendance.Dtos;
using SMIT.HR.Application.Common.Exceptions;
using SMIT.HR.Domain.Attendance;
using SMIT.HR.Domain.Attendance.Enums;

namespace SMIT.HR.Application.Attendance.Justifications.Commands.CreateAttendanceJustification;

public sealed record CreateAttendanceJustificationCommand(
    Guid EmployeeId,
    Guid? AttendanceRecordId,
    DateOnly WorkDate,
    AttendanceJustificationType JustificationType,
    string Reason,
    string? Notes) : ICommand<AttendanceJustificationDto>;

public sealed class CreateAttendanceJustificationCommandValidator
    : AbstractValidator<CreateAttendanceJustificationCommand>
{
    public CreateAttendanceJustificationCommandValidator()
    {
        RuleFor(x => x.EmployeeId).NotEmpty();
        RuleFor(x => x.AttendanceRecordId).NotEqual(Guid.Empty).When(x => x.AttendanceRecordId.HasValue);
        RuleFor(x => x.JustificationType).IsInEnum();
        RuleFor(x => x.Reason).NotEmpty().MaximumLength(500);
        RuleFor(x => x.Notes).MaximumLength(1000).When(x => !string.IsNullOrWhiteSpace(x.Notes));
    }
}

public sealed class CreateAttendanceJustificationCommandHandler
    : ICommandHandler<CreateAttendanceJustificationCommand, AttendanceJustificationDto>
{
    private readonly IEmployeeRepository _employeeRepository;
    private readonly IAttendanceRecordRepository _recordRepository;
    private readonly IAttendanceJustificationRepository _justificationRepository;
    private readonly IUnitOfWork _unitOfWork;

    public CreateAttendanceJustificationCommandHandler(
        IEmployeeRepository employeeRepository,
        IAttendanceRecordRepository recordRepository,
        IAttendanceJustificationRepository justificationRepository,
        IUnitOfWork unitOfWork)
    {
        _employeeRepository = employeeRepository;
        _recordRepository = recordRepository;
        _justificationRepository = justificationRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<AttendanceJustificationDto> Handle(
        CreateAttendanceJustificationCommand request,
        CancellationToken cancellationToken)
    {
        if (!await _employeeRepository.ExistsByIdAsync(request.EmployeeId, cancellationToken))
        {
            throw new NotFoundException($"Employee '{request.EmployeeId}' was not found.");
        }

        if (request.AttendanceRecordId.HasValue)
        {
            var record = await _recordRepository.GetByIdReadOnlyAsync(
                request.AttendanceRecordId.Value,
                cancellationToken);

            if (record is null)
            {
                throw new NotFoundException($"Attendance record '{request.AttendanceRecordId}' was not found.");
            }

            if (record.EmployeeId != request.EmployeeId)
            {
                throw new ConflictException("Attendance record does not belong to the selected employee.");
            }
        }

        var justification = AttendanceJustification.Create(
            request.EmployeeId,
            request.AttendanceRecordId,
            request.WorkDate,
            request.JustificationType,
            request.Reason,
            request.Notes);

        await _justificationRepository.AddAsync(justification, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return justification.ToDto();
    }
}
