using FluentValidation;
using SMIT.HR.Application.Abstractions.Messaging;
using SMIT.HR.Application.Abstractions.Persistence;
using SMIT.HR.Application.Common.Exceptions;
using SMIT.HR.Application.Payroll.Common;
using SMIT.HR.Application.Payroll.Dtos;
using SMIT.HR.Domain.Payroll.Enums;
using SMIT.HR.Domain.Payroll.Payslips;

namespace SMIT.HR.Application.Payroll.Payslips.Commands.GeneratePayslips;

public sealed record GeneratePayslipsCommand(Guid PayrollRunId) : ICommand<PayslipGenerationResultDto>;

public sealed class GeneratePayslipsCommandValidator : AbstractValidator<GeneratePayslipsCommand>
{
    public GeneratePayslipsCommandValidator()
    {
        RuleFor(x => x.PayrollRunId).NotEmpty();
    }
}

public sealed class GeneratePayslipsCommandHandler
    : ICommandHandler<GeneratePayslipsCommand, PayslipGenerationResultDto>
{
    private readonly IPayrollPeriodRepository _periodRepository;
    private readonly IPayrollRunRepository _runRepository;
    private readonly IPayslipRepository _payslipRepository;
    private readonly IUnitOfWork _unitOfWork;

    public GeneratePayslipsCommandHandler(
        IPayrollPeriodRepository periodRepository,
        IPayrollRunRepository runRepository,
        IPayslipRepository payslipRepository,
        IUnitOfWork unitOfWork)
    {
        _periodRepository = periodRepository;
        _runRepository = runRepository;
        _payslipRepository = payslipRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<PayslipGenerationResultDto> Handle(
        GeneratePayslipsCommand request,
        CancellationToken cancellationToken)
    {
        var run = await _runRepository.GetByIdReadOnlyAsync(request.PayrollRunId, cancellationToken);
        if (run is null)
        {
            throw new NotFoundException($"Payroll run '{request.PayrollRunId}' was not found.");
        }

        if (run.Status is not PayrollRunStatus.Calculated and not PayrollRunStatus.Finalized)
        {
            throw new ConflictException("Payslips can only be generated from calculated or finalized payroll runs.");
        }

        if (run.Employees.Count == 0)
        {
            throw new ConflictException("Payslip generation requires calculated payroll employee results.");
        }

        if (run.Employees.Any(employee => employee.Lines.Count == 0))
        {
            throw new ConflictException("Payslip generation requires payroll line snapshots for every employee result.");
        }

        var period = await _periodRepository.GetByIdReadOnlyAsync(run.PayrollPeriodId, cancellationToken);
        if (period is null)
        {
            throw new NotFoundException($"Payroll period '{run.PayrollPeriodId}' was not found.");
        }

        var existingEmployeeResultIds = await _payslipRepository.GetExistingPayrollRunEmployeeIdsAsync(
            request.PayrollRunId,
            cancellationToken);
        var existingEmployeeResultIdSet = existingEmployeeResultIds.ToHashSet();
        var generatedAtUtc = DateTime.UtcNow;

        var payslipsToCreate = run.Employees
            .Where(employee => !existingEmployeeResultIdSet.Contains(employee.Id))
            .Select(employee => Payslip.CreateFromPayrollRunEmployee(run, period, employee, generatedAtUtc))
            .ToArray();

        if (payslipsToCreate.Length != 0)
        {
            await _payslipRepository.AddRangeAsync(payslipsToCreate, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }

        var payslips = await _payslipRepository.GetByPayrollRunReadOnlyAsync(
            request.PayrollRunId,
            cancellationToken);

        return new PayslipGenerationResultDto(
            request.PayrollRunId,
            payslipsToCreate.Length,
            existingEmployeeResultIds.Count,
            payslips.Select(payslip => payslip.ToDto()).ToArray());
    }
}
