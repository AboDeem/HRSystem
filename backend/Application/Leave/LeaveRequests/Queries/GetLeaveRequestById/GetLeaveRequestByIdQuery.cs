using FluentValidation;
using SMIT.HR.Application.Abstractions.Messaging;
using SMIT.HR.Application.Abstractions.Persistence;
using SMIT.HR.Application.Common.Exceptions;
using SMIT.HR.Application.Leave.Common;
using SMIT.HR.Application.Leave.Dtos;

namespace SMIT.HR.Application.Leave.LeaveRequests.Queries.GetLeaveRequestById;

public sealed record GetLeaveRequestByIdQuery(Guid Id) : IQuery<LeaveRequestDto>;

public sealed class GetLeaveRequestByIdQueryValidator : AbstractValidator<GetLeaveRequestByIdQuery>
{
    public GetLeaveRequestByIdQueryValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
    }
}

public sealed class GetLeaveRequestByIdQueryHandler : IQueryHandler<GetLeaveRequestByIdQuery, LeaveRequestDto>
{
    private readonly ILeaveRequestRepository _leaveRequestRepository;

    public GetLeaveRequestByIdQueryHandler(ILeaveRequestRepository leaveRequestRepository)
    {
        _leaveRequestRepository = leaveRequestRepository;
    }

    public async Task<LeaveRequestDto> Handle(GetLeaveRequestByIdQuery request, CancellationToken cancellationToken)
    {
        var leaveRequest = await _leaveRequestRepository.GetByIdReadOnlyAsync(request.Id, cancellationToken);
        if (leaveRequest is null)
        {
            throw new NotFoundException($"Leave request '{request.Id}' was not found.");
        }

        return leaveRequest.ToDto();
    }
}
