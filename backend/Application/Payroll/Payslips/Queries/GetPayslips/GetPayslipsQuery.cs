using FluentValidation;
using SMIT.HR.Application.Abstractions.Messaging;
using SMIT.HR.Application.Abstractions.Persistence;
using SMIT.HR.Application.Common.Models;
using SMIT.HR.Application.Payroll.Common;
using SMIT.HR.Application.Payroll.Dtos;

namespace SMIT.HR.Application.Payroll.Payslips.Queries.GetPayslips;

public sealed record GetPayslipsQuery(
    int PageNumber = 1,
    int PageSize = 20,
    Guid? PayrollRunId = null,
    Guid? EmployeeId = null) : IQuery<PagedResult<PayslipDto>>;

public sealed class GetPayslipsQueryValidator : AbstractValidator<GetPayslipsQuery>
{
    public GetPayslipsQueryValidator()
    {
        RuleFor(x => x.PageNumber).GreaterThanOrEqualTo(1);
        RuleFor(x => x.PageSize).InclusiveBetween(1, 100);
        RuleFor(x => x.PayrollRunId).NotEqual(Guid.Empty).When(x => x.PayrollRunId.HasValue);
        RuleFor(x => x.EmployeeId).NotEqual(Guid.Empty).When(x => x.EmployeeId.HasValue);
    }
}

public sealed class GetPayslipsQueryHandler : IQueryHandler<GetPayslipsQuery, PagedResult<PayslipDto>>
{
    private readonly IPayslipRepository _payslipRepository;

    public GetPayslipsQueryHandler(IPayslipRepository payslipRepository)
    {
        _payslipRepository = payslipRepository;
    }

    public async Task<PagedResult<PayslipDto>> Handle(
        GetPayslipsQuery request,
        CancellationToken cancellationToken)
    {
        var result = await _payslipRepository.GetPagedAsync(
            new PayslipFilter(
                request.PageNumber,
                request.PageSize,
                request.PayrollRunId,
                request.EmployeeId),
            cancellationToken);

        return result.ToDtoResult();
    }
}
