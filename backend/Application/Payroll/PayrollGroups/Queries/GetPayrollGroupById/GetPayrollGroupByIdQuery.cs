using FluentValidation;
using SMIT.HR.Application.Abstractions.Messaging;
using SMIT.HR.Application.Abstractions.Persistence;
using SMIT.HR.Application.Common.Exceptions;
using SMIT.HR.Application.Payroll.Common;
using SMIT.HR.Application.Payroll.Dtos;

namespace SMIT.HR.Application.Payroll.PayrollGroups.Queries.GetPayrollGroupById;

public sealed record GetPayrollGroupByIdQuery(Guid GroupId) : IQuery<PayrollGroupDto>;

public sealed class GetPayrollGroupByIdQueryValidator : AbstractValidator<GetPayrollGroupByIdQuery>
{
    public GetPayrollGroupByIdQueryValidator()
    {
        RuleFor(x => x.GroupId).NotEmpty();
    }
}

public sealed class GetPayrollGroupByIdQueryHandler : IQueryHandler<GetPayrollGroupByIdQuery, PayrollGroupDto>
{
    private readonly IPayrollGroupRepository _groupRepository;

    public GetPayrollGroupByIdQueryHandler(IPayrollGroupRepository groupRepository)
    {
        _groupRepository = groupRepository;
    }

    public async Task<PayrollGroupDto> Handle(GetPayrollGroupByIdQuery request, CancellationToken cancellationToken)
    {
        var group = await _groupRepository.GetByIdReadOnlyAsync(request.GroupId, cancellationToken);
        if (group is null)
        {
            throw new NotFoundException($"Payroll group '{request.GroupId}' was not found.");
        }

        return group.ToDto();
    }
}
