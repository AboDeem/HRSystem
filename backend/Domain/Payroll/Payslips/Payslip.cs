using SMIT.HR.Domain.Common;
using SMIT.HR.Domain.EmploymentContracts.Enums;
using SMIT.HR.Domain.Payroll.Enums;
using SMIT.HR.Domain.Payroll.PayrollRuns;

namespace SMIT.HR.Domain.Payroll.Payslips;

public sealed class Payslip : AuditableEntity
{
    private readonly List<PayslipLine> _lines = new();

    private Payslip()
    {
    }

    private Payslip(
        Guid payrollRunId,
        Guid payrollRunEmployeeId,
        Guid employeeId,
        string employeeNumber,
        string employeeNameEnglish,
        string employeeNameArabic,
        Guid payrollPeriodId,
        string payrollPeriodCode,
        string payrollPeriodName,
        DateOnly payrollPeriodStartDate,
        DateOnly payrollPeriodEndDate,
        Guid payrollGroupId,
        string payrollGroupCode,
        string payrollGroupNameEnglish,
        string payrollGroupNameArabic,
        Guid? employmentContractId,
        string? contractNumber,
        ContractType? contractType,
        decimal? contractBasicSalary,
        decimal? contractHousingAllowance,
        decimal? contractTransportationAllowance,
        decimal grossEarnings,
        decimal totalDeductions,
        decimal netSalary,
        DateTime generatedAtUtc,
        IEnumerable<PayslipLine> lines)
    {
        ValidateRequiredId(payrollRunId, nameof(payrollRunId));
        ValidateRequiredId(payrollRunEmployeeId, nameof(payrollRunEmployeeId));
        ValidateRequiredId(employeeId, nameof(employeeId));
        ValidateRequiredId(payrollPeriodId, nameof(payrollPeriodId));
        ValidateRequiredId(payrollGroupId, nameof(payrollGroupId));
        ValidateTotals(grossEarnings, totalDeductions, netSalary);

        PayrollRunId = payrollRunId;
        PayrollRunEmployeeId = payrollRunEmployeeId;
        EmployeeId = employeeId;
        EmployeeNumber = NormalizeCode(employeeNumber, nameof(employeeNumber));
        EmployeeNameEnglish = NormalizeDisplayValue(employeeNameEnglish, nameof(employeeNameEnglish));
        EmployeeNameArabic = NormalizeDisplayValue(employeeNameArabic, nameof(employeeNameArabic));
        PayrollPeriodId = payrollPeriodId;
        PayrollPeriodCode = NormalizeCode(payrollPeriodCode, nameof(payrollPeriodCode));
        PayrollPeriodName = NormalizeDisplayValue(payrollPeriodName, nameof(payrollPeriodName));
        PayrollPeriodStartDate = payrollPeriodStartDate;
        PayrollPeriodEndDate = payrollPeriodEndDate;
        PayrollGroupId = payrollGroupId;
        PayrollGroupCode = NormalizeCode(payrollGroupCode, nameof(payrollGroupCode));
        PayrollGroupNameEnglish = NormalizeDisplayValue(payrollGroupNameEnglish, nameof(payrollGroupNameEnglish));
        PayrollGroupNameArabic = NormalizeDisplayValue(payrollGroupNameArabic, nameof(payrollGroupNameArabic));
        EmploymentContractId = employmentContractId;
        ContractNumber = NormalizeOptionalDisplayValue(contractNumber);
        ContractType = contractType;
        ContractBasicSalary = contractBasicSalary;
        ContractHousingAllowance = contractHousingAllowance;
        ContractTransportationAllowance = contractTransportationAllowance;
        GrossEarnings = grossEarnings;
        TotalDeductions = totalDeductions;
        NetSalary = netSalary;
        GeneratedAtUtc = generatedAtUtc;
        Status = PayslipStatus.Generated;
        ReplaceLines(lines);
    }

    public Guid PayrollRunId { get; private set; }

    public Guid PayrollRunEmployeeId { get; private set; }

    public Guid EmployeeId { get; private set; }

    public string EmployeeNumber { get; private set; } = string.Empty;

    public string EmployeeNameEnglish { get; private set; } = string.Empty;

    public string EmployeeNameArabic { get; private set; } = string.Empty;

    public Guid PayrollPeriodId { get; private set; }

    public string PayrollPeriodCode { get; private set; } = string.Empty;

    public string PayrollPeriodName { get; private set; } = string.Empty;

    public DateOnly PayrollPeriodStartDate { get; private set; }

    public DateOnly PayrollPeriodEndDate { get; private set; }

    public Guid PayrollGroupId { get; private set; }

    public string PayrollGroupCode { get; private set; } = string.Empty;

    public string PayrollGroupNameEnglish { get; private set; } = string.Empty;

    public string PayrollGroupNameArabic { get; private set; } = string.Empty;

    public Guid? EmploymentContractId { get; private set; }

    public string? ContractNumber { get; private set; }

    public ContractType? ContractType { get; private set; }

    public decimal? ContractBasicSalary { get; private set; }

    public decimal? ContractHousingAllowance { get; private set; }

    public decimal? ContractTransportationAllowance { get; private set; }

    public decimal GrossEarnings { get; private set; }

    public decimal TotalDeductions { get; private set; }

    public decimal NetSalary { get; private set; }

    public DateTime GeneratedAtUtc { get; private set; }

    public PayslipStatus Status { get; private set; }

    public IReadOnlyCollection<PayslipLine> Lines => _lines;

    public static Payslip CreateFromPayrollRunEmployee(
        PayrollRun run,
        PayrollPeriod period,
        PayrollRunEmployee employee,
        DateTime generatedAtUtc)
    {
        var lines = employee.Lines.Select(line => PayslipLine.Create(
            line.ComponentCode,
            line.ComponentNameEnglish,
            line.ComponentNameArabic,
            line.ComponentType,
            line.ComponentCategory,
            line.Amount,
            line.SignedAmount,
            line.IsEarning,
            line.IsDeduction));

        return new Payslip(
            run.Id,
            employee.Id,
            employee.EmployeeId,
            employee.EmployeeNumber,
            employee.EmployeeNameEnglish,
            employee.EmployeeNameArabic,
            period.Id,
            period.Code,
            period.Name,
            period.StartDate,
            period.EndDate,
            employee.PayrollGroupId,
            employee.PayrollGroupCode,
            employee.PayrollGroupNameEnglish,
            employee.PayrollGroupNameArabic,
            employee.EmploymentContractId,
            employee.ContractNumber,
            employee.ContractType,
            employee.ContractBasicSalary,
            employee.ContractHousingAllowance,
            employee.ContractTransportationAllowance,
            employee.TotalEarnings,
            employee.TotalDeductions,
            employee.NetPay,
            generatedAtUtc,
            lines);
    }

    private void ReplaceLines(IEnumerable<PayslipLine> lines)
    {
        var lineList = lines.ToList();
        if (lineList.Count == 0)
        {
            throw new ArgumentException("Payslip requires at least one line.", nameof(lines));
        }

        _lines.Clear();
        _lines.AddRange(lineList);
    }

    private static void ValidateRequiredId(Guid value, string parameterName)
    {
        if (value == Guid.Empty)
        {
            throw new ArgumentException("Identifier is required.", parameterName);
        }
    }

    private static void ValidateTotals(decimal grossEarnings, decimal totalDeductions, decimal netSalary)
    {
        if (grossEarnings < 0)
        {
            throw new ArgumentException("Gross earnings must be zero or greater.", nameof(grossEarnings));
        }

        if (totalDeductions < 0)
        {
            throw new ArgumentException("Total deductions must be zero or greater.", nameof(totalDeductions));
        }

        if (netSalary != grossEarnings - totalDeductions)
        {
            throw new ArgumentException("Net salary must equal gross earnings minus total deductions.", nameof(netSalary));
        }
    }

    private static string NormalizeCode(string value, string parameterName)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new ArgumentException("Value is required.", parameterName);
        }

        return value.Trim().ToUpperInvariant();
    }

    private static string NormalizeDisplayValue(string value, string parameterName)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new ArgumentException("Value is required.", parameterName);
        }

        return value.Trim();
    }

    private static string? NormalizeOptionalDisplayValue(string? value)
    {
        return string.IsNullOrWhiteSpace(value) ? null : value.Trim();
    }
}
