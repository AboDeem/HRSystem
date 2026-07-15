using FluentValidation;
using SMIT.HR.Application.Abstractions.Messaging;
using SMIT.HR.Application.Abstractions.Persistence;
using SMIT.HR.Application.Common.Exceptions;
using SMIT.HR.Application.Common.Models;
using SMIT.HR.Application.Payroll.Common;
using SMIT.HR.Application.Payroll.Dtos;

namespace SMIT.HR.Application.Payroll.PayrollRuns.Queries.GetPayrollRunEmployees;

public sealed record GetPayrollRunEmployeesQuery(
    Guid PayrollRunId,
    int PageNumber = 1,
    int PageSize = 20,
    Guid? EmployeeId = null) : IQuery<PagedResult<PayrollRunEmployeeDto>>;

public sealed class GetPayrollRunEmployeesQueryValidator : AbstractValidator<GetPayrollRunEmployeesQuery>
{
    public GetPayrollRunEmployeesQueryValidator()
    {
        RuleFor(x => x.PayrollRunId).NotEmpty();
        RuleFor(x => x.PageNumber).GreaterThan(0);
        RuleFor(x => x.PageSize).InclusiveBetween(1, 100);
    }
}

public sealed class GetPayrollRunEmployeesQueryHandler
    : IQueryHandler<GetPayrollRunEmployeesQuery, PagedResult<PayrollRunEmployeeDto>>
{
    private readonly IPayrollRunRepository _runRepository;

    public GetPayrollRunEmployeesQueryHandler(IPayrollRunRepository runRepository)
    {
        _runRepository = runRepository;
    }

    public async Task<PagedResult<PayrollRunEmployeeDto>> Handle(
        GetPayrollRunEmployeesQuery request,
        CancellationToken cancellationToken)
    {
        if (!await _runRepository.ExistsByIdAsync(request.PayrollRunId, cancellationToken))
        {
            throw new NotFoundException($"Payroll run '{request.PayrollRunId}' was not found.");
        }

        var result = await _runRepository.GetEmployeeResultsAsync(
            request.PayrollRunId,
            new PayrollRunEmployeeFilter(request.PageNumber, request.PageSize, request.EmployeeId),
            cancellationToken);

        return result.ToDtoResult();
    }
}
