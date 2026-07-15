using FluentValidation;
using SMIT.HR.Application.Abstractions.Messaging;
using SMIT.HR.Application.Abstractions.Persistence;
using SMIT.HR.Application.Common.Models;
using SMIT.HR.Application.Payroll.Common;
using SMIT.HR.Application.Payroll.Dtos;
using SMIT.HR.Domain.Payroll.Enums;

namespace SMIT.HR.Application.Payroll.PayrollPeriods.Queries.GetPayrollPeriods;

public sealed record GetPayrollPeriodsQuery(
    int PageNumber = 1,
    int PageSize = 20,
    string? Search = null,
    PayrollPeriodStatus? Status = null) : IQuery<PagedResult<PayrollPeriodDto>>;

public sealed class GetPayrollPeriodsQueryValidator : AbstractValidator<GetPayrollPeriodsQuery>
{
    public GetPayrollPeriodsQueryValidator()
    {
        RuleFor(x => x.PageNumber).GreaterThan(0);
        RuleFor(x => x.PageSize).InclusiveBetween(1, 100);
        RuleFor(x => x.Search).MaximumLength(100).When(x => !string.IsNullOrWhiteSpace(x.Search));
        RuleFor(x => x.Status).IsInEnum().When(x => x.Status.HasValue);
    }
}

public sealed class GetPayrollPeriodsQueryHandler
    : IQueryHandler<GetPayrollPeriodsQuery, PagedResult<PayrollPeriodDto>>
{
    private readonly IPayrollPeriodRepository _periodRepository;

    public GetPayrollPeriodsQueryHandler(IPayrollPeriodRepository periodRepository)
    {
        _periodRepository = periodRepository;
    }

    public async Task<PagedResult<PayrollPeriodDto>> Handle(
        GetPayrollPeriodsQuery request,
        CancellationToken cancellationToken)
    {
        var result = await _periodRepository.GetPagedAsync(
            new PayrollPeriodFilter(request.PageNumber, request.PageSize, request.Search, request.Status),
            cancellationToken);

        return result.ToDtoResult();
    }
}
