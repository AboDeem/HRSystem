using System.Text.RegularExpressions;
using FluentValidation;
using SMIT.HR.Application.Abstractions.Messaging;
using SMIT.HR.Application.Abstractions.Persistence;
using SMIT.HR.Application.Common.Exceptions;
using SMIT.HR.Application.Payroll.Common;
using SMIT.HR.Application.Payroll.Dtos;
using SMIT.HR.Domain.Employees;
using SMIT.HR.Domain.Payroll.Enums;
using SMIT.HR.Domain.Payroll.Payslips;
using SMIT.HR.Domain.Payroll.Wps;

namespace SMIT.HR.Application.Payroll.Wps.Commands.GenerateWpsFile;

public sealed record GenerateWpsFileCommand(
    Guid PayrollRunId,
    Guid? GeneratedByUserId,
    string? Notes) : ICommand<WpsFileGenerationResultDto>;

public sealed class GenerateWpsFileCommandValidator : AbstractValidator<GenerateWpsFileCommand>
{
    public GenerateWpsFileCommandValidator()
    {
        RuleFor(x => x.PayrollRunId).NotEmpty();
        RuleFor(x => x.GeneratedByUserId).NotEqual(Guid.Empty).When(x => x.GeneratedByUserId.HasValue);
        RuleFor(x => x.Notes).MaximumLength(1000).When(x => !string.IsNullOrWhiteSpace(x.Notes));
    }
}

public sealed class GenerateWpsFileCommandHandler
    : ICommandHandler<GenerateWpsFileCommand, WpsFileGenerationResultDto>
{
    private static readonly Regex SaudiIbanRegex = new("^SA[0-9A-Z]{22}$", RegexOptions.Compiled);

    private readonly IEmployeeRepository _employeeRepository;
    private readonly IPayrollRunRepository _runRepository;
    private readonly IPayslipRepository _payslipRepository;
    private readonly IWpsFileRepository _wpsFileRepository;
    private readonly IUnitOfWork _unitOfWork;

    public GenerateWpsFileCommandHandler(
        IEmployeeRepository employeeRepository,
        IPayrollRunRepository runRepository,
        IPayslipRepository payslipRepository,
        IWpsFileRepository wpsFileRepository,
        IUnitOfWork unitOfWork)
    {
        _employeeRepository = employeeRepository;
        _runRepository = runRepository;
        _payslipRepository = payslipRepository;
        _wpsFileRepository = wpsFileRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<WpsFileGenerationResultDto> Handle(
        GenerateWpsFileCommand request,
        CancellationToken cancellationToken)
    {
        var run = await _runRepository.GetByIdReadOnlyAsync(request.PayrollRunId, cancellationToken);
        if (run is null)
        {
            throw new NotFoundException($"Payroll run '{request.PayrollRunId}' was not found.");
        }

        if (run.Status != PayrollRunStatus.Finalized)
        {
            throw new ConflictException("WPS files can only be generated from finalized payroll runs.");
        }

        var existingFile = await _wpsFileRepository.GetActiveByPayrollRunReadOnlyAsync(
            request.PayrollRunId,
            cancellationToken);

        if (existingFile is not null)
        {
            return new WpsFileGenerationResultDto(
                request.PayrollRunId,
                false,
                true,
                existingFile.ToDto());
        }

        if (run.Employees.Count == 0)
        {
            throw new ConflictException("WPS generation requires finalized payroll employee results.");
        }

        var payslips = await _payslipRepository.GetByPayrollRunReadOnlyAsync(
            request.PayrollRunId,
            cancellationToken);

        if (payslips.Count == 0)
        {
            throw new ConflictException("WPS generation requires generated payslips for this payroll run.");
        }

        if (payslips.Count != run.Employees.Count)
        {
            throw new ConflictException("WPS generation requires a payslip for every finalized payroll employee result.");
        }

        var generatedAtUtc = DateTime.UtcNow;
        var lines = new List<WpsFileLine>(payslips.Count);

        var employeesById = await _employeeRepository.GetByIdsReadOnlyAsync(
            payslips.Select(payslip => payslip.EmployeeId).Distinct().ToList(),
            cancellationToken);

        foreach (var payslip in payslips)
        {
            if (!employeesById.TryGetValue(payslip.EmployeeId, out var employee))
            {
                throw new ConflictException($"Employee '{payslip.EmployeeId}' for payslip '{payslip.Id}' was not found.");
            }

            ValidateEmployeeWpsData(employee, payslip.EmployeeNumber);
            ValidatePayslipForWps(payslip);

            lines.Add(WpsFileLine.Create(
                payslip.EmployeeId,
                payslip.EmployeeNumber,
                payslip.EmployeeNameEnglish,
                payslip.EmployeeNameArabic,
                employee.IdentityDocument.DocumentType,
                employee.IdentityDocument.Number,
                employee.BankAccount.BankName,
                employee.BankAccount.Iban,
                payslip.NetSalary,
                GetPayslipComponentAmount(payslip, SalaryComponentCategory.BasicSalary),
                GetPayslipComponentAmount(payslip, SalaryComponentCategory.HousingAllowance),
                payslip.GrossEarnings,
                payslip.TotalDeductions,
                payslip.PayrollPeriodStartDate,
                payslip.PayrollPeriodEndDate,
                notes: null,
                validationErrors: null));
        }

        var firstPayslip = payslips.First();
        var payrollGroupSnapshot = GetPayrollGroupSnapshot(payslips);
        var batchNumber = CreateBatchNumber(run.Id, generatedAtUtc);
        var wpsFile = WpsFile.Create(
            run.Id,
            firstPayslip.PayrollPeriodId,
            firstPayslip.PayrollPeriodCode,
            firstPayslip.PayrollPeriodName,
            firstPayslip.PayrollPeriodStartDate,
            firstPayslip.PayrollPeriodEndDate,
            payrollGroupSnapshot.PayrollGroupId,
            payrollGroupSnapshot.PayrollGroupCode,
            payrollGroupSnapshot.PayrollGroupNameEnglish,
            payrollGroupSnapshot.PayrollGroupNameArabic,
            batchNumber,
            $"{batchNumber}.csv",
            "CSV",
            generatedAtUtc,
            request.GeneratedByUserId,
            request.Notes ?? "Generated from finalized payroll payslip snapshots. Export metadata only; no external upload or bank transfer execution.",
            lines);

        await _wpsFileRepository.AddAsync(wpsFile, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return new WpsFileGenerationResultDto(
            request.PayrollRunId,
            true,
            false,
            wpsFile.ToDto());
    }

    private static void ValidateEmployeeWpsData(Employee employee, string employeeNumber)
    {
        if (employee.IdentityDocument is null
            || string.IsNullOrWhiteSpace(employee.IdentityDocument.Number))
        {
            throw new ConflictException($"Employee '{employeeNumber}' is missing a National ID/Iqama number for WPS.");
        }

        if (employee.BankAccount is null || string.IsNullOrWhiteSpace(employee.BankAccount.BankName))
        {
            throw new ConflictException($"Employee '{employeeNumber}' is missing bank name for WPS.");
        }

        if (employee.BankAccount is null || string.IsNullOrWhiteSpace(employee.BankAccount.Iban))
        {
            throw new ConflictException($"Employee '{employeeNumber}' is missing IBAN for WPS.");
        }

        if (!SaudiIbanRegex.IsMatch(employee.BankAccount.Iban))
        {
            throw new ConflictException($"Employee '{employeeNumber}' has an invalid Saudi IBAN for WPS.");
        }
    }

    private static void ValidatePayslipForWps(Payslip payslip)
    {
        if (payslip.NetSalary < 0)
        {
            throw new ConflictException($"Payslip '{payslip.Id}' has a negative net salary and cannot be included in WPS.");
        }

        if (payslip.Lines.Count == 0)
        {
            throw new ConflictException($"Payslip '{payslip.Id}' has no line snapshots for WPS generation.");
        }
    }

    private static decimal GetPayslipComponentAmount(Payslip payslip, SalaryComponentCategory category)
    {
        return payslip.Lines
            .Where(line => line.ComponentCategory == category)
            .Sum(line => line.Amount);
    }

    private static PayrollGroupSnapshot GetPayrollGroupSnapshot(IReadOnlyCollection<Payslip> payslips)
    {
        var firstPayslip = payslips.First();
        var hasSingleGroup = payslips.All(payslip => payslip.PayrollGroupId == firstPayslip.PayrollGroupId);

        return hasSingleGroup
            ? new PayrollGroupSnapshot(
                firstPayslip.PayrollGroupId,
                firstPayslip.PayrollGroupCode,
                firstPayslip.PayrollGroupNameEnglish,
                firstPayslip.PayrollGroupNameArabic)
            : new PayrollGroupSnapshot(null, null, null, null);
    }

    private static string CreateBatchNumber(Guid payrollRunId, DateTime generatedAtUtc)
    {
        return $"WPS-{generatedAtUtc:yyyyMMddHHmmss}-{payrollRunId.ToString("N")[..8]}";
    }

    private sealed record PayrollGroupSnapshot(
        Guid? PayrollGroupId,
        string? PayrollGroupCode,
        string? PayrollGroupNameEnglish,
        string? PayrollGroupNameArabic);
}
