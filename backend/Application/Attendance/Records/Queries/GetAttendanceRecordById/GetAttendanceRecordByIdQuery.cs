using FluentValidation;
using SMIT.HR.Application.Abstractions.Messaging;
using SMIT.HR.Application.Abstractions.Persistence;
using SMIT.HR.Application.Attendance.Common;
using SMIT.HR.Application.Attendance.Dtos;
using SMIT.HR.Application.Common.Exceptions;

namespace SMIT.HR.Application.Attendance.Records.Queries.GetAttendanceRecordById;

public sealed record GetAttendanceRecordByIdQuery(Guid AttendanceRecordId) : IQuery<AttendanceRecordDto>;

public sealed class GetAttendanceRecordByIdQueryValidator : AbstractValidator<GetAttendanceRecordByIdQuery>
{
    public GetAttendanceRecordByIdQueryValidator()
    {
        RuleFor(x => x.AttendanceRecordId).NotEmpty();
    }
}

public sealed class GetAttendanceRecordByIdQueryHandler
    : IQueryHandler<GetAttendanceRecordByIdQuery, AttendanceRecordDto>
{
    private readonly IAttendanceRecordRepository _recordRepository;

    public GetAttendanceRecordByIdQueryHandler(IAttendanceRecordRepository recordRepository)
    {
        _recordRepository = recordRepository;
    }

    public async Task<AttendanceRecordDto> Handle(
        GetAttendanceRecordByIdQuery request,
        CancellationToken cancellationToken)
    {
        var record = await _recordRepository.GetByIdReadOnlyAsync(request.AttendanceRecordId, cancellationToken);
        if (record is null)
        {
            throw new NotFoundException($"Attendance record '{request.AttendanceRecordId}' was not found.");
        }

        return record.ToDto();
    }
}
