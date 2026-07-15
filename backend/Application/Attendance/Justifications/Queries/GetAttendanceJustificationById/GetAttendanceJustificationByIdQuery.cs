using FluentValidation;
using SMIT.HR.Application.Abstractions.Messaging;
using SMIT.HR.Application.Abstractions.Persistence;
using SMIT.HR.Application.Attendance.Common;
using SMIT.HR.Application.Attendance.Dtos;
using SMIT.HR.Application.Common.Exceptions;

namespace SMIT.HR.Application.Attendance.Justifications.Queries.GetAttendanceJustificationById;

public sealed record GetAttendanceJustificationByIdQuery(Guid JustificationId) : IQuery<AttendanceJustificationDto>;

public sealed class GetAttendanceJustificationByIdQueryValidator
    : AbstractValidator<GetAttendanceJustificationByIdQuery>
{
    public GetAttendanceJustificationByIdQueryValidator()
    {
        RuleFor(x => x.JustificationId).NotEmpty();
    }
}

public sealed class GetAttendanceJustificationByIdQueryHandler
    : IQueryHandler<GetAttendanceJustificationByIdQuery, AttendanceJustificationDto>
{
    private readonly IAttendanceJustificationRepository _justificationRepository;

    public GetAttendanceJustificationByIdQueryHandler(
        IAttendanceJustificationRepository justificationRepository)
    {
        _justificationRepository = justificationRepository;
    }

    public async Task<AttendanceJustificationDto> Handle(
        GetAttendanceJustificationByIdQuery request,
        CancellationToken cancellationToken)
    {
        var justification = await _justificationRepository.GetByIdReadOnlyAsync(
            request.JustificationId,
            cancellationToken);

        if (justification is null)
        {
            throw new NotFoundException($"Attendance justification '{request.JustificationId}' was not found.");
        }

        return justification.ToDto();
    }
}
