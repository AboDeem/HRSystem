using FluentValidation;
using SMIT.HR.Application.Abstractions.Messaging;
using SMIT.HR.Application.Abstractions.Persistence;
using SMIT.HR.Application.Common.Exceptions;
using SMIT.HR.Application.Payroll.Common;
using SMIT.HR.Application.Payroll.Dtos;
using SMIT.HR.Domain.Payroll.Enums;

namespace SMIT.HR.Application.Payroll.PayrollRuns.Commands.FinalizePayrollRun;

public sealed record FinalizePayrollRunCommand(Guid PayrollRunId) : ICommand<PayrollRunDto>;

public sealed class FinalizePayrollRunCommandValidator : AbstractValidator<FinalizePayrollRunCommand>
{
    public FinalizePayrollRunCommandValidator()
    {
        RuleFor(x => x.PayrollRunId).NotEmpty();
    }
}

public sealed class FinalizePayrollRunCommandHandler
    : ICommandHandler<FinalizePayrollRunCommand, PayrollRunDto>
{
    private readonly IPayrollRunRepository _runRepository;
    private readonly IUnitOfWork _unitOfWork;

    public FinalizePayrollRunCommandHandler(
        IPayrollRunRepository runRepository,
        IUnitOfWork unitOfWork)
    {
        _runRepository = runRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<PayrollRunDto> Handle(
        FinalizePayrollRunCommand request,
        CancellationToken cancellationToken)
    {
        var run = await _runRepository.GetByIdAsync(request.PayrollRunId, cancellationToken);
        if (run is null)
        {
            throw new NotFoundException($"Payroll run '{request.PayrollRunId}' was not found.");
        }

        if (run.Status != PayrollRunStatus.Calculated)
        {
            throw new ConflictException("Only calculated payroll runs can be finalized.");
        }

        if (run.Employees.Count == 0)
        {
            throw new ConflictException("Payroll run cannot be finalized without calculated employee results.");
        }

        run.FinalizeRun(DateTime.UtcNow);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return run.ToDto();
    }
}
