using FluentValidation;
using SMIT.HR.Application.Abstractions.Messaging;
using SMIT.HR.Application.Abstractions.Persistence;
using SMIT.HR.Application.Common.Exceptions;
using SMIT.HR.Application.Common.Models;
using SMIT.HR.Application.Payroll.Common;
using SMIT.HR.Application.Payroll.Dtos;

namespace SMIT.HR.Application.Payroll.PayrollRuns.Queries.GetPayrollRunLines;

public sealed record GetPayrollRunLinesQuery(
    Guid PayrollRunId,
    int PageNumber = 1,
    int PageSize = 20,
    Guid? EmployeeId = null) : IQuery<PagedResult<PayrollRunLineDto>>;

public sealed class GetPayrollRunLinesQueryValidator : AbstractValidator<GetPayrollRunLinesQuery>
{
    public GetPayrollRunLinesQueryValidator()
    {
        RuleFor(x => x.PayrollRunId).NotEmpty();
        RuleFor(x => x.PageNumber).GreaterThan(0);
        RuleFor(x => x.PageSize).InclusiveBetween(1, 100);
    }
}

public sealed class GetPayrollRunLinesQueryHandler
    : IQueryHandler<GetPayrollRunLinesQuery, PagedResult<PayrollRunLineDto>>
{
    private readonly IPayrollRunRepository _runRepository;

    public GetPayrollRunLinesQueryHandler(IPayrollRunRepository runRepository)
    {
        _runRepository = runRepository;
    }

    public async Task<PagedResult<PayrollRunLineDto>> Handle(
        GetPayrollRunLinesQuery request,
        CancellationToken cancellationToken)
    {
        if (!await _runRepository.ExistsByIdAsync(request.PayrollRunId, cancellationToken))
        {
            throw new NotFoundException($"Payroll run '{request.PayrollRunId}' was not found.");
        }

        var result = await _runRepository.GetLineSnapshotsAsync(
            request.PayrollRunId,
            new PayrollRunLineFilter(request.PageNumber, request.PageSize, request.EmployeeId),
            cancellationToken);

        return result.ToDtoResult();
    }
}
