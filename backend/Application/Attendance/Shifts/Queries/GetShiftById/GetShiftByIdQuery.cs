using FluentValidation;
using SMIT.HR.Application.Abstractions.Messaging;
using SMIT.HR.Application.Abstractions.Persistence;
using SMIT.HR.Application.Attendance.Common;
using SMIT.HR.Application.Attendance.Dtos;
using SMIT.HR.Application.Common.Exceptions;

namespace SMIT.HR.Application.Attendance.Shifts.Queries.GetShiftById;

public sealed record GetShiftByIdQuery(Guid ShiftId) : IQuery<ShiftDto>;

public sealed class GetShiftByIdQueryValidator : AbstractValidator<GetShiftByIdQuery>
{
    public GetShiftByIdQueryValidator()
    {
        RuleFor(x => x.ShiftId).NotEmpty();
    }
}

public sealed class GetShiftByIdQueryHandler : IQueryHandler<GetShiftByIdQuery, ShiftDto>
{
    private readonly IShiftRepository _shiftRepository;

    public GetShiftByIdQueryHandler(IShiftRepository shiftRepository)
    {
        _shiftRepository = shiftRepository;
    }

    public async Task<ShiftDto> Handle(GetShiftByIdQuery request, CancellationToken cancellationToken)
    {
        var shift = await _shiftRepository.GetByIdReadOnlyAsync(request.ShiftId, cancellationToken);
        if (shift is null)
        {
            throw new NotFoundException($"Shift '{request.ShiftId}' was not found.");
        }

        return shift.ToDto();
    }
}
