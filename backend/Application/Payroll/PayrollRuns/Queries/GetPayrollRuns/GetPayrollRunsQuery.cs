using FluentValidation;
using SMIT.HR.Application.Abstractions.Messaging;
using SMIT.HR.Application.Abstractions.Persistence;
using SMIT.HR.Application.Common.Models;
using SMIT.HR.Application.Payroll.Common;
using SMIT.HR.Application.Payroll.Dtos;
using SMIT.HR.Domain.Payroll.Enums;

namespace SMIT.HR.Application.Payroll.PayrollRuns.Queries.GetPayrollRuns;

public sealed record GetPayrollRunsQuery(
    int PageNumber = 1,
    int PageSize = 20,
    Guid? PayrollPeriodId = null,
    Guid? PayrollGroupId = null,
    PayrollRunStatus? Status = null) : IQuery<PagedResult<PayrollRunDto>>;

public sealed class GetPayrollRunsQueryValidator : AbstractValidator<GetPayrollRunsQuery>
{
    public GetPayrollRunsQueryValidator()
    {
        RuleFor(x => x.PageNumber).GreaterThan(0);
        RuleFor(x => x.PageSize).InclusiveBetween(1, 100);
        RuleFor(x => x.Status).IsInEnum().When(x => x.Status.HasValue);
    }
}

public sealed class GetPayrollRunsQueryHandler : IQueryHandler<GetPayrollRunsQuery, PagedResult<PayrollRunDto>>
{
    private readonly IPayrollRunRepository _runRepository;

    public GetPayrollRunsQueryHandler(IPayrollRunRepository runRepository)
    {
        _runRepository = runRepository;
    }

    public async Task<PagedResult<PayrollRunDto>> Handle(GetPayrollRunsQuery request, CancellationToken cancellationToken)
    {
        var result = await _runRepository.GetPagedAsync(
            new PayrollRunFilter(
                request.PageNumber,
                request.PageSize,
                request.PayrollPeriodId,
                request.PayrollGroupId,
                request.Status),
            cancellationToken);

        return result.ToDtoResult();
    }
}
