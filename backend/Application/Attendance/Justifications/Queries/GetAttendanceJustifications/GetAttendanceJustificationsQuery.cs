using FluentValidation;
using SMIT.HR.Application.Abstractions.Messaging;
using SMIT.HR.Application.Abstractions.Persistence;
using SMIT.HR.Application.Attendance.Common;
using SMIT.HR.Application.Attendance.Dtos;
using SMIT.HR.Application.Common.Models;

namespace SMIT.HR.Application.Attendance.Justifications.Queries.GetAttendanceJustifications;

public sealed record GetAttendanceJustificationsQuery(
    int PageNumber = 1,
    int PageSize = 20,
    Guid? EmployeeId = null,
    DateOnly? WorkDateFrom = null,
    DateOnly? WorkDateTo = null) : IQuery<PagedResult<AttendanceJustificationDto>>;

public sealed class GetAttendanceJustificationsQueryValidator
    : AbstractValidator<GetAttendanceJustificationsQuery>
{
    public GetAttendanceJustificationsQueryValidator()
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

public sealed class GetAttendanceJustificationsQueryHandler
    : IQueryHandler<GetAttendanceJustificationsQuery, PagedResult<AttendanceJustificationDto>>
{
    private readonly IAttendanceJustificationRepository _justificationRepository;

    public GetAttendanceJustificationsQueryHandler(
        IAttendanceJustificationRepository justificationRepository)
    {
        _justificationRepository = justificationRepository;
    }

    public async Task<PagedResult<AttendanceJustificationDto>> Handle(
        GetAttendanceJustificationsQuery request,
        CancellationToken cancellationToken)
    {
        var filter = new AttendanceJustificationFilter(
            request.PageNumber,
            request.PageSize,
            request.EmployeeId,
            request.WorkDateFrom,
            request.WorkDateTo);

        var justifications = await _justificationRepository.GetPagedAsync(filter, cancellationToken);
        return justifications.ToDtoResult();
    }
}
