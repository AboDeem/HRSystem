using FluentValidation;
using SMIT.HR.Application.Abstractions.Messaging;
using SMIT.HR.Application.Abstractions.Persistence;
using SMIT.HR.Application.Common.Exceptions;
using SMIT.HR.Application.Payroll.Common;
using SMIT.HR.Application.Payroll.Dtos;

namespace SMIT.HR.Application.Payroll.Payslips.Queries.GetPayslipById;

public sealed record GetPayslipByIdQuery(Guid PayslipId) : IQuery<PayslipDto>;

public sealed class GetPayslipByIdQueryValidator : AbstractValidator<GetPayslipByIdQuery>
{
    public GetPayslipByIdQueryValidator()
    {
        RuleFor(x => x.PayslipId).NotEmpty();
    }
}

public sealed class GetPayslipByIdQueryHandler : IQueryHandler<GetPayslipByIdQuery, PayslipDto>
{
    private readonly IPayslipRepository _payslipRepository;

    public GetPayslipByIdQueryHandler(IPayslipRepository payslipRepository)
    {
        _payslipRepository = payslipRepository;
    }

    public async Task<PayslipDto> Handle(GetPayslipByIdQuery request, CancellationToken cancellationToken)
    {
        var payslip = await _payslipRepository.GetByIdReadOnlyAsync(request.PayslipId, cancellationToken);
        if (payslip is null)
        {
            throw new NotFoundException($"Payslip '{request.PayslipId}' was not found.");
        }

        return payslip.ToDto();
    }
}
