using FluentValidation;
using SMIT.HR.Application.Abstractions.Messaging;
using SMIT.HR.Application.Abstractions.Persistence;
using SMIT.HR.Application.Common.Exceptions;
using SMIT.HR.Application.Leave.Common;
using SMIT.HR.Application.Leave.Dtos;

namespace SMIT.HR.Application.Leave.LeaveBalances.Queries.GetLeaveBalanceById;

public sealed record GetLeaveBalanceByIdQuery(Guid Id) : IQuery<LeaveBalanceDto>;

public sealed class GetLeaveBalanceByIdQueryValidator : AbstractValidator<GetLeaveBalanceByIdQuery>
{
    public GetLeaveBalanceByIdQueryValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
    }
}

public sealed class GetLeaveBalanceByIdQueryHandler : IQueryHandler<GetLeaveBalanceByIdQuery, LeaveBalanceDto>
{
    private readonly ILeaveBalanceRepository _leaveBalanceRepository;

    public GetLeaveBalanceByIdQueryHandler(ILeaveBalanceRepository leaveBalanceRepository)
    {
        _leaveBalanceRepository = leaveBalanceRepository;
    }

    public async Task<LeaveBalanceDto> Handle(GetLeaveBalanceByIdQuery request, CancellationToken cancellationToken)
    {
        var balance = await _leaveBalanceRepository.GetByIdReadOnlyAsync(request.Id, cancellationToken);
        if (balance is null)
        {
            throw new NotFoundException($"Leave balance '{request.Id}' was not found.");
        }

        return balance.ToDto();
    }
}
