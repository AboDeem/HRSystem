using FluentValidation;
using SMIT.HR.Application.Abstractions.Messaging;
using SMIT.HR.Application.Abstractions.Persistence;
using SMIT.HR.Application.Common.Exceptions;
using SMIT.HR.Application.Leave.Common;
using SMIT.HR.Application.Leave.Dtos;

namespace SMIT.HR.Application.Leave.LeaveTypes.Queries.GetLeaveTypeById;

public sealed record GetLeaveTypeByIdQuery(Guid LeaveTypeId) : IQuery<LeaveTypeDto>;

public sealed class GetLeaveTypeByIdQueryValidator : AbstractValidator<GetLeaveTypeByIdQuery>
{
    public GetLeaveTypeByIdQueryValidator() => RuleFor(x => x.LeaveTypeId).NotEmpty();
}

public sealed class GetLeaveTypeByIdQueryHandler : IQueryHandler<GetLeaveTypeByIdQuery, LeaveTypeDto>
{
    private readonly ILeaveTypeRepository _leaveTypeRepository;

    public GetLeaveTypeByIdQueryHandler(ILeaveTypeRepository leaveTypeRepository)
    {
        _leaveTypeRepository = leaveTypeRepository;
    }

    public async Task<LeaveTypeDto> Handle(GetLeaveTypeByIdQuery request, CancellationToken cancellationToken)
    {
        var leaveType = await _leaveTypeRepository.GetByIdReadOnlyAsync(request.LeaveTypeId, cancellationToken);
        if (leaveType is null)
        {
            throw new NotFoundException($"Leave type '{request.LeaveTypeId}' was not found.");
        }

        return leaveType.ToDto();
    }
}
