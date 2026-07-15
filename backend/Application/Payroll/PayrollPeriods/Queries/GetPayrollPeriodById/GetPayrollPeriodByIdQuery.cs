using FluentValidation;
using SMIT.HR.Application.Abstractions.Messaging;
using SMIT.HR.Application.Abstractions.Persistence;
using SMIT.HR.Application.Common.Exceptions;
using SMIT.HR.Application.Payroll.Common;
using SMIT.HR.Application.Payroll.Dtos;

namespace SMIT.HR.Application.Payroll.PayrollPeriods.Queries.GetPayrollPeriodById;

public sealed record GetPayrollPeriodByIdQuery(Guid Id) : IQuery<PayrollPeriodDto>;

public sealed class GetPayrollPeriodByIdQueryValidator : AbstractValidator<GetPayrollPeriodByIdQuery>
{
    public GetPayrollPeriodByIdQueryValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
    }
}

public sealed class GetPayrollPeriodByIdQueryHandler : IQueryHandler<GetPayrollPeriodByIdQuery, PayrollPeriodDto>
{
    private readonly IPayrollPeriodRepository _periodRepository;

    public GetPayrollPeriodByIdQueryHandler(IPayrollPeriodRepository periodRepository)
    {
        _periodRepository = periodRepository;
    }

    public async Task<PayrollPeriodDto> Handle(GetPayrollPeriodByIdQuery request, CancellationToken cancellationToken)
    {
        var period = await _periodRepository.GetByIdReadOnlyAsync(request.Id, cancellationToken);
        if (period is null)
        {
            throw new NotFoundException($"Payroll period '{request.Id}' was not found.");
        }

        return period.ToDto();
    }
}
