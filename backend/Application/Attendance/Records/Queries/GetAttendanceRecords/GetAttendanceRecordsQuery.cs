using FluentValidation;
using SMIT.HR.Application.Abstractions.Messaging;
using SMIT.HR.Application.Abstractions.Persistence;
using SMIT.HR.Application.Attendance.Common;
using SMIT.HR.Application.Attendance.Dtos;
using SMIT.HR.Application.Common.Models;

namespace SMIT.HR.Application.Attendance.Records.Queries.GetAttendanceRecords;

public sealed record GetAttendanceRecordsQuery(
    int PageNumber = 1,
    int PageSize = 20,
    Guid? EmployeeId = null,
    DateOnly? WorkDateFrom = null,
    DateOnly? WorkDateTo = null) : IQuery<PagedResult<AttendanceRecordDto>>;

public sealed class GetAttendanceRecordsQueryValidator : AbstractValidator<GetAttendanceRecordsQuery>
{
    public GetAttendanceRecordsQueryValidator()
    {
        RuleFor(x => x.PageNumber).GreaterThan(0);
        RuleFor(x => x.PageSize).InclusiveBetween(1, 100);
        RuleFor(x => x.EmployeeId).NotEqual(Guid.Empty).When(x => x.EmployeeId.HasValue);
        RuleFor(x => x)
            .Must(x => !x.WorkDateFrom.HasValue
                       || !x.WorkDateTo.HasValue
                       || x.WorkDateTo.Value >= x.WorkDateFrom.Value)
            .WithMessage("Work date to cannot be earlier than work date from.");
    }
}

public sealed class GetAttendanceRecordsQueryHandler
    : IQueryHandler<GetAttendanceRecordsQuery, PagedResult<AttendanceRecordDto>>
{
    private readonly IAttendanceRecordRepository _recordRepository;

    public GetAttendanceRecordsQueryHandler(IAttendanceRecordRepository recordRepository)
    {
        _recordRepository = recordRepository;
    }

    public async Task<PagedResult<AttendanceRecordDto>> Handle(
        GetAttendanceRecordsQuery request,
        CancellationToken cancellationToken)
    {
        var filter = new AttendanceRecordFilter(
            request.PageNumber,
            request.PageSize,
            request.EmployeeId,
            request.WorkDateFrom,
            request.WorkDateTo);

        var records = await _recordRepository.GetPagedAsync(filter, cancellationToken);
        return records.ToDtoResult();
    }
}
