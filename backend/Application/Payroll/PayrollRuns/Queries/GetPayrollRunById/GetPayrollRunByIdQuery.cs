using FluentValidation;
using SMIT.HR.Application.Abstractions.Messaging;
using SMIT.HR.Application.Abstractions.Persistence;
using SMIT.HR.Application.Common.Exceptions;
using SMIT.HR.Application.Payroll.Common;
using SMIT.HR.Application.Payroll.Dtos;

namespace SMIT.HR.Application.Payroll.PayrollRuns.Queries.GetPayrollRunById;

public sealed record GetPayrollRunByIdQuery(Guid Id) : IQuery<PayrollRunDto>;

public sealed class GetPayrollRunByIdQueryValidator : AbstractValidator<GetPayrollRunByIdQuery>
{
    public GetPayrollRunByIdQueryValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
    }
}

public sealed class GetPayrollRunByIdQueryHandler : IQueryHandler<GetPayrollRunByIdQuery, PayrollRunDto>
{
    private readonly IPayrollRunRepository _runRepository;

    public GetPayrollRunByIdQueryHandler(IPayrollRunRepository runRepository)
    {
        _runRepository = runRepository;
    }

    public async Task<PayrollRunDto> Handle(GetPayrollRunByIdQuery request, CancellationToken cancellationToken)
    {
        var run = await _runRepository.GetByIdReadOnlyAsync(request.Id, cancellationToken);
        if (run is null)
        {
            throw new NotFoundException($"Payroll run '{request.Id}' was not found.");
        }

        return run.ToDto();
    }
}
