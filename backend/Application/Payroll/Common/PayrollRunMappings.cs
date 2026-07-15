using SMIT.HR.Application.Common.Models;
using SMIT.HR.Application.Payroll.Dtos;
using SMIT.HR.Domain.Payroll.BankExports;
using SMIT.HR.Domain.Payroll.Payslips;
using SMIT.HR.Domain.Payroll.PayrollRuns;
using SMIT.HR.Domain.Payroll.Wps;

namespace SMIT.HR.Application.Payroll.Common;

internal static class PayrollRunMappings
{
    public static PayrollPeriodDto ToDto(this PayrollPeriod period)
    {
        return new PayrollPeriodDto(
            period.Id,
            period.Code,
            period.Name,
            period.StartDate,
            period.EndDate,
            period.Status,
            period.IsActive,
            period.CreatedAtUtc,
            period.ModifiedAtUtc);
    }

    public static PayrollRunDto ToDto(this PayrollRun run)
    {
        return new PayrollRunDto(
            run.Id,
            run.PayrollPeriodId,
            run.PayrollGroupId,
            run.Status,
            run.CalculatedAtUtc,
            run.FinalizedAtUtc,
            run.Notes,
            run.Employees.Count,
            run.Employees.Sum(employee => employee.TotalEarnings),
            run.Employees.Sum(employee => employee.TotalDeductions),
            run.Employees.Sum(employee => employee.NetPay),
            run.CreatedAtUtc,
            run.ModifiedAtUtc);
    }

    public static PayrollRunEmployeeDto ToDto(this PayrollRunEmployee employee)
    {
        return new PayrollRunEmployeeDto(
            employee.Id,
            employee.PayrollRunId,
            employee.EmployeeId,
            employee.EmployeeNumber,
            employee.EmployeeNameEnglish,
            employee.EmployeeNameArabic,
            employee.PayrollGroupId,
            employee.PayrollGroupCode,
            employee.PayrollGroupNameEnglish,
            employee.PayrollGroupNameArabic,
            employee.EmployeeSalaryPackageId,
            employee.EmploymentContractId,
            employee.ContractNumber,
            employee.ContractType?.ToString(),
            employee.ContractBasicSalary,
            employee.ContractHousingAllowance,
            employee.ContractTransportationAllowance,
            employee.PackageEffectiveFrom,
            employee.PackageEffectiveTo,
            employee.TotalEarnings,
            employee.TotalDeductions,
            employee.NetPay,
            employee.CalculationStatus,
            employee.CalculationNotes,
            employee.Lines.Select(ToDto).ToArray(),
            employee.CreatedAtUtc,
            employee.ModifiedAtUtc);
    }

    public static PayrollRunLineDto ToDto(this PayrollRunLine line)
    {
        return new PayrollRunLineDto(
            line.Id,
            line.PayrollRunEmployeeId,
            line.SalaryComponentId,
            line.ComponentCode,
            line.ComponentNameEnglish,
            line.ComponentNameArabic,
            line.ComponentType,
            line.ComponentCategory,
            line.IsEarning,
            line.IsDeduction,
            line.Amount,
            line.SignedAmount);
    }

    public static PayslipDto ToDto(this Payslip payslip)
    {
        return new PayslipDto(
            payslip.Id,
            payslip.PayrollRunId,
            payslip.PayrollRunEmployeeId,
            payslip.EmployeeId,
            payslip.EmployeeNumber,
            payslip.EmployeeNameEnglish,
            payslip.EmployeeNameArabic,
            payslip.PayrollPeriodId,
            payslip.PayrollPeriodCode,
            payslip.PayrollPeriodName,
            payslip.PayrollPeriodStartDate,
            payslip.PayrollPeriodEndDate,
            payslip.PayrollGroupId,
            payslip.PayrollGroupCode,
            payslip.PayrollGroupNameEnglish,
            payslip.PayrollGroupNameArabic,
            payslip.EmploymentContractId,
            payslip.ContractNumber,
            payslip.ContractType?.ToString(),
            payslip.ContractBasicSalary,
            payslip.ContractHousingAllowance,
            payslip.ContractTransportationAllowance,
            payslip.GrossEarnings,
            payslip.TotalDeductions,
            payslip.NetSalary,
            payslip.GeneratedAtUtc,
            payslip.Status,
            payslip.Lines.Select(ToDto).ToArray(),
            payslip.CreatedAtUtc,
            payslip.ModifiedAtUtc);
    }

    public static PayslipLineDto ToDto(this PayslipLine line)
    {
        return new PayslipLineDto(
            line.Id,
            line.PayslipId,
            line.ComponentCode,
            line.ComponentNameEnglish,
            line.ComponentNameArabic,
            line.ComponentType,
            line.ComponentCategory,
            line.Amount,
            line.SignedAmount,
            line.IsEarning,
            line.IsDeduction);
    }

    public static WpsFileDto ToDto(this WpsFile wpsFile)
    {
        return new WpsFileDto(
            wpsFile.Id,
            wpsFile.PayrollRunId,
            wpsFile.PayrollPeriodId,
            wpsFile.PayrollPeriodCode,
            wpsFile.PayrollPeriodName,
            wpsFile.PayrollPeriodStartDate,
            wpsFile.PayrollPeriodEndDate,
            wpsFile.PayrollGroupId,
            wpsFile.PayrollGroupCode,
            wpsFile.PayrollGroupNameEnglish,
            wpsFile.PayrollGroupNameArabic,
            wpsFile.BatchNumber,
            wpsFile.ExportFileName,
            wpsFile.ExportFormat,
            wpsFile.Status,
            wpsFile.GeneratedAtUtc,
            wpsFile.GeneratedByUserId,
            wpsFile.TotalEmployees,
            wpsFile.TotalAmount,
            wpsFile.Notes,
            wpsFile.IsActive,
            wpsFile.CreatedAtUtc,
            wpsFile.ModifiedAtUtc);
    }

    public static WpsFileLineDto ToDto(this WpsFileLine line)
    {
        return new WpsFileLineDto(
            line.Id,
            line.WpsFileId,
            line.EmployeeId,
            line.EmployeeNumber,
            line.EmployeeNameEnglish,
            line.EmployeeNameArabic,
            line.IdentityDocumentType,
            line.IdentityDocumentNumber,
            line.BankName,
            line.Iban,
            line.NetSalary,
            line.BasicSalary,
            line.HousingAllowance,
            line.TotalEarnings,
            line.TotalDeductions,
            line.PayrollPeriodStartDate,
            line.PayrollPeriodEndDate,
            line.Notes,
            line.ValidationErrors);
    }

    public static BankExportBatchDto ToDto(this BankExportBatch batch)
    {
        return new BankExportBatchDto(
            batch.Id,
            batch.PayrollRunId,
            batch.WpsFileId,
            batch.PayrollPeriodId,
            batch.PayrollPeriodCode,
            batch.PayrollPeriodName,
            batch.PayrollPeriodStartDate,
            batch.PayrollPeriodEndDate,
            batch.PayrollGroupId,
            batch.PayrollGroupCode,
            batch.PayrollGroupNameEnglish,
            batch.PayrollGroupNameArabic,
            batch.BatchNumber,
            batch.BankName,
            batch.BankCode,
            batch.ExportFileName,
            batch.ExportFormat,
            batch.Status,
            batch.GeneratedAtUtc,
            batch.GeneratedByUserId,
            batch.TotalEmployees,
            batch.TotalAmount,
            batch.Notes,
            batch.IsActive,
            batch.CreatedAtUtc,
            batch.ModifiedAtUtc);
    }

    public static BankExportLineDto ToDto(this BankExportLine line)
    {
        return new BankExportLineDto(
            line.Id,
            line.BankExportBatchId,
            line.EmployeeId,
            line.EmployeeNumber,
            line.EmployeeNameEnglish,
            line.EmployeeNameArabic,
            line.BankName,
            line.Iban,
            line.NetSalary,
            line.PayrollPeriodStartDate,
            line.PayrollPeriodEndDate,
            line.PaymentReference,
            line.Notes,
            line.ValidationErrors);
    }

    public static PagedResult<PayrollPeriodDto> ToDtoResult(this PagedResult<PayrollPeriod> periods)
    {
        return new PagedResult<PayrollPeriodDto>(
            periods.Items.Select(ToDto).ToArray(),
            periods.TotalCount,
            periods.PageNumber,
            periods.PageSize);
    }

    public static PagedResult<PayrollRunDto> ToDtoResult(this PagedResult<PayrollRun> runs)
    {
        return new PagedResult<PayrollRunDto>(
            runs.Items.Select(ToDto).ToArray(),
            runs.TotalCount,
            runs.PageNumber,
            runs.PageSize);
    }

    public static PagedResult<PayrollRunEmployeeDto> ToDtoResult(this PagedResult<PayrollRunEmployee> employees)
    {
        return new PagedResult<PayrollRunEmployeeDto>(
            employees.Items.Select(ToDto).ToArray(),
            employees.TotalCount,
            employees.PageNumber,
            employees.PageSize);
    }

    public static PagedResult<PayrollRunLineDto> ToDtoResult(this PagedResult<PayrollRunLine> lines)
    {
        return new PagedResult<PayrollRunLineDto>(
            lines.Items.Select(ToDto).ToArray(),
            lines.TotalCount,
            lines.PageNumber,
            lines.PageSize);
    }

    public static PagedResult<PayslipDto> ToDtoResult(this PagedResult<Payslip> payslips)
    {
        return new PagedResult<PayslipDto>(
            payslips.Items.Select(ToDto).ToArray(),
            payslips.TotalCount,
            payslips.PageNumber,
            payslips.PageSize);
    }

    public static PagedResult<WpsFileDto> ToDtoResult(this PagedResult<WpsFile> wpsFiles)
    {
        return new PagedResult<WpsFileDto>(
            wpsFiles.Items.Select(ToDto).ToArray(),
            wpsFiles.TotalCount,
            wpsFiles.PageNumber,
            wpsFiles.PageSize);
    }

    public static PagedResult<WpsFileLineDto> ToDtoResult(this PagedResult<WpsFileLine> lines)
    {
        return new PagedResult<WpsFileLineDto>(
            lines.Items.Select(ToDto).ToArray(),
            lines.TotalCount,
            lines.PageNumber,
            lines.PageSize);
    }

    public static PagedResult<BankExportBatchDto> ToDtoResult(this PagedResult<BankExportBatch> batches)
    {
        return new PagedResult<BankExportBatchDto>(
            batches.Items.Select(ToDto).ToArray(),
            batches.TotalCount,
            batches.PageNumber,
            batches.PageSize);
    }

    public static PagedResult<BankExportLineDto> ToDtoResult(this PagedResult<BankExportLine> lines)
    {
        return new PagedResult<BankExportLineDto>(
            lines.Items.Select(ToDto).ToArray(),
            lines.TotalCount,
            lines.PageNumber,
            lines.PageSize);
    }
}
