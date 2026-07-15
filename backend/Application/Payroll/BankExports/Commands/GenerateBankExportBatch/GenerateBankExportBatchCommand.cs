using System.Text.RegularExpressions;
using FluentValidation;
using SMIT.HR.Application.Abstractions.Messaging;
using SMIT.HR.Application.Abstractions.Persistence;
using SMIT.HR.Application.Common.Exceptions;
using SMIT.HR.Application.Payroll.Common;
using SMIT.HR.Application.Payroll.Dtos;
using SMIT.HR.Domain.Payroll.BankExports;
using SMIT.HR.Domain.Payroll.Enums;
using SMIT.HR.Domain.Payroll.Wps;

namespace SMIT.HR.Application.Payroll.BankExports.Commands.GenerateBankExportBatch;

public sealed record GenerateBankExportBatchCommand(
    Guid PayrollRunId,
    Guid? WpsFileId,
    Guid? GeneratedByUserId,
    string? BankName,
    string? BankCode,
    string? Notes) : ICommand<BankExportGenerationResultDto>;

public sealed class GenerateBankExportBatchCommandValidator : AbstractValidator<GenerateBankExportBatchCommand>
{
    public GenerateBankExportBatchCommandValidator()
    {
        RuleFor(x => x.PayrollRunId).NotEmpty();
        RuleFor(x => x.WpsFileId).NotEqual(Guid.Empty).When(x => x.WpsFileId.HasValue);
        RuleFor(x => x.GeneratedByUserId).NotEqual(Guid.Empty).When(x => x.GeneratedByUserId.HasValue);
        RuleFor(x => x.BankName).MaximumLength(150).When(x => !string.IsNullOrWhiteSpace(x.BankName));
        RuleFor(x => x.BankCode).MaximumLength(30).When(x => !string.IsNullOrWhiteSpace(x.BankCode));
        RuleFor(x => x.Notes).MaximumLength(1000).When(x => !string.IsNullOrWhiteSpace(x.Notes));
    }
}

public sealed class GenerateBankExportBatchCommandHandler
    : ICommandHandler<GenerateBankExportBatchCommand, BankExportGenerationResultDto>
{
    private static readonly Regex SaudiIbanRegex = new("^SA[0-9A-Z]{22}$", RegexOptions.Compiled);

    private readonly IPayrollRunRepository _runRepository;
    private readonly IPayslipRepository _payslipRepository;
    private readonly IWpsFileRepository _wpsFileRepository;
    private readonly IBankExportBatchRepository _bankExportBatchRepository;
    private readonly IUnitOfWork _unitOfWork;

    public GenerateBankExportBatchCommandHandler(
        IPayrollRunRepository runRepository,
        IPayslipRepository payslipRepository,
        IWpsFileRepository wpsFileRepository,
        IBankExportBatchRepository bankExportBatchRepository,
        IUnitOfWork unitOfWork)
    {
        _runRepository = runRepository;
        _payslipRepository = payslipRepository;
        _wpsFileRepository = wpsFileRepository;
        _bankExportBatchRepository = bankExportBatchRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<BankExportGenerationResultDto> Handle(
        GenerateBankExportBatchCommand request,
        CancellationToken cancellationToken)
    {
        var run = await _runRepository.GetByIdReadOnlyAsync(request.PayrollRunId, cancellationToken);
        if (run is null)
        {
            throw new NotFoundException($"Payroll run '{request.PayrollRunId}' was not found.");
        }

        if (run.Status != PayrollRunStatus.Finalized)
        {
            throw new ConflictException("Bank export batches can only be generated from finalized payroll runs.");
        }

        var existingBatch = await _bankExportBatchRepository.GetActiveByPayrollRunReadOnlyAsync(
            request.PayrollRunId,
            cancellationToken);

        if (existingBatch is not null)
        {
            return new BankExportGenerationResultDto(
                request.PayrollRunId,
                false,
                true,
                existingBatch.ToDto());
        }

        if (run.Employees.Count == 0)
        {
            throw new ConflictException("Bank export generation requires finalized payroll employee results.");
        }

        var payslips = await _payslipRepository.GetByPayrollRunReadOnlyAsync(
            request.PayrollRunId,
            cancellationToken);

        if (payslips.Count == 0)
        {
            throw new ConflictException("Bank export generation requires generated payslips for this payroll run.");
        }

        var wpsFile = await GetWpsFileAsync(request, cancellationToken);
        ValidateWpsFileForBankExport(wpsFile, request.PayrollRunId, payslips.Count);

        var generatedAtUtc = DateTime.UtcNow;
        var batchNumber = CreateBatchNumber(request.PayrollRunId, generatedAtUtc);
        var lines = wpsFile.Lines
            .OrderBy(line => line.EmployeeNumber)
            .Select(line =>
            {
                ValidateWpsLineForBankExport(line);

                return BankExportLine.Create(
                    line.EmployeeId,
                    line.EmployeeNumber,
                    line.EmployeeNameEnglish,
                    line.EmployeeNameArabic,
                    line.BankName,
                    line.Iban,
                    line.NetSalary,
                    line.PayrollPeriodStartDate,
                    line.PayrollPeriodEndDate,
                    CreatePaymentReference(batchNumber, line.EmployeeNumber),
                    notes: null,
                    validationErrors: null);
            })
            .ToArray();

        var bankName = request.BankName ?? GetSingleBankName(lines);
        var batch = BankExportBatch.Create(
            request.PayrollRunId,
            wpsFile.Id,
            wpsFile.PayrollPeriodId,
            wpsFile.PayrollPeriodCode,
            wpsFile.PayrollPeriodName,
            wpsFile.PayrollPeriodStartDate,
            wpsFile.PayrollPeriodEndDate,
            wpsFile.PayrollGroupId,
            wpsFile.PayrollGroupCode,
            wpsFile.PayrollGroupNameEnglish,
            wpsFile.PayrollGroupNameArabic,
            batchNumber,
            bankName,
            request.BankCode,
            $"{batchNumber}.csv",
            "CSV",
            generatedAtUtc,
            request.GeneratedByUserId,
            request.Notes ?? "Generated from WPS payroll snapshots. Export metadata only; no bank transfer execution.",
            lines);

        await _bankExportBatchRepository.AddAsync(batch, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return new BankExportGenerationResultDto(
            request.PayrollRunId,
            true,
            false,
            batch.ToDto());
    }

    private async Task<WpsFile> GetWpsFileAsync(
        GenerateBankExportBatchCommand request,
        CancellationToken cancellationToken)
    {
        if (request.WpsFileId.HasValue)
        {
            var requestedFile = await _wpsFileRepository.GetByIdReadOnlyAsync(request.WpsFileId.Value, cancellationToken);
            if (requestedFile is null)
            {
                throw new NotFoundException($"WPS file '{request.WpsFileId.Value}' was not found.");
            }

            return requestedFile;
        }

        var activeFile = await _wpsFileRepository.GetActiveByPayrollRunReadOnlyAsync(
            request.PayrollRunId,
            cancellationToken);

        if (activeFile is null)
        {
            throw new ConflictException("Bank export generation requires an active generated WPS file for this payroll run.");
        }

        return activeFile;
    }

    private static void ValidateWpsFileForBankExport(
        WpsFile wpsFile,
        Guid payrollRunId,
        int payslipCount)
    {
        if (wpsFile.PayrollRunId != payrollRunId)
        {
            throw new ConflictException("The selected WPS file does not belong to the requested payroll run.");
        }

        if (!wpsFile.IsActive || wpsFile.Status == WpsFileStatus.Cancelled)
        {
            throw new ConflictException("The selected WPS file is not active for bank export generation.");
        }

        if (wpsFile.Status is not (WpsFileStatus.Generated or WpsFileStatus.Downloaded))
        {
            throw new ConflictException("The selected WPS file must be generated before bank export generation.");
        }

        if (wpsFile.Lines.Count == 0)
        {
            throw new ConflictException("Bank export generation requires WPS file lines.");
        }

        if (wpsFile.Lines.Count != payslipCount)
        {
            throw new ConflictException("Bank export generation requires WPS lines to match generated payslips.");
        }

        var lineTotal = wpsFile.Lines.Sum(line => line.NetSalary);
        if (lineTotal != wpsFile.TotalAmount)
        {
            throw new ConflictException("WPS file total amount does not match line net salary totals.");
        }
    }

    private static void ValidateWpsLineForBankExport(WpsFileLine line)
    {
        if (string.IsNullOrWhiteSpace(line.BankName))
        {
            throw new ConflictException($"Employee '{line.EmployeeNumber}' is missing bank name for bank export.");
        }

        if (string.IsNullOrWhiteSpace(line.Iban))
        {
            throw new ConflictException($"Employee '{line.EmployeeNumber}' is missing IBAN for bank export.");
        }

        if (!SaudiIbanRegex.IsMatch(line.Iban))
        {
            throw new ConflictException($"Employee '{line.EmployeeNumber}' has an invalid Saudi IBAN for bank export.");
        }

        if (line.NetSalary < 0)
        {
            throw new ConflictException($"Employee '{line.EmployeeNumber}' has a negative net salary for bank export.");
        }
    }

    private static string? GetSingleBankName(IReadOnlyCollection<BankExportLine> lines)
    {
        var firstBankName = lines.First().BankName;
        return lines.All(line => line.BankName == firstBankName) ? firstBankName : null;
    }

    private static string CreateBatchNumber(Guid payrollRunId, DateTime generatedAtUtc)
    {
        return $"BANK-{generatedAtUtc:yyyyMMddHHmmss}-{payrollRunId.ToString("N")[..8]}";
    }

    private static string CreatePaymentReference(string batchNumber, string employeeNumber)
    {
        return $"PAY-{batchNumber}-{employeeNumber}";
    }
}
