using SMIT.HR.Domain.Common;
using SMIT.HR.Domain.EmploymentContracts.Enums;
using SMIT.HR.Domain.Payroll.Enums;

namespace SMIT.HR.Domain.Payroll.PayrollRuns;

public sealed class PayrollRunEmployee : AuditableEntity
{
    private readonly List<PayrollRunLine> _lines = new();

    private PayrollRunEmployee()
    {
    }

    private PayrollRunEmployee(
        Guid employeeId,
        string employeeNumber,
        string employeeNameEnglish,
        string employeeNameArabic,
        Guid payrollGroupId,
        string payrollGroupCode,
        string payrollGroupNameEnglish,
        string payrollGroupNameArabic,
        Guid employeeSalaryPackageId,
        Guid? employmentContractId,
        string? contractNumber,
        ContractType? contractType,
        decimal? contractBasicSalary,
        decimal? contractHousingAllowance,
        decimal? contractTransportationAllowance,
        DateOnly packageEffectiveFrom,
        DateOnly? packageEffectiveTo,
        IEnumerable<PayrollRunLine> lines,
        string calculationStatus,
        string? calculationNotes)
    {
        ValidateRequiredId(employeeId, nameof(employeeId));
        ValidateRequiredId(payrollGroupId, nameof(payrollGroupId));
        ValidateRequiredId(employeeSalaryPackageId, nameof(employeeSalaryPackageId));

        EmployeeId = employeeId;
        EmployeeNumber = NormalizeCode(employeeNumber, nameof(employeeNumber));
        EmployeeNameEnglish = NormalizeDisplayValue(employeeNameEnglish, nameof(employeeNameEnglish));
        EmployeeNameArabic = NormalizeDisplayValue(employeeNameArabic, nameof(employeeNameArabic));
        PayrollGroupId = payrollGroupId;
        PayrollGroupCode = NormalizeCode(payrollGroupCode, nameof(payrollGroupCode));
        PayrollGroupNameEnglish = NormalizeDisplayValue(payrollGroupNameEnglish, nameof(payrollGroupNameEnglish));
        PayrollGroupNameArabic = NormalizeDisplayValue(payrollGroupNameArabic, nameof(payrollGroupNameArabic));
        EmployeeSalaryPackageId = employeeSalaryPackageId;
        EmploymentContractId = employmentContractId;
        ContractNumber = NormalizeOptionalDisplayValue(contractNumber);
        ContractType = contractType;
        ContractBasicSalary = contractBasicSalary;
        ContractHousingAllowance = contractHousingAllowance;
        ContractTransportationAllowance = contractTransportationAllowance;
        PackageEffectiveFrom = packageEffectiveFrom;
        PackageEffectiveTo = packageEffectiveTo;
        CalculationStatus = NormalizeDisplayValue(calculationStatus, nameof(calculationStatus));
        CalculationNotes = NormalizeOptionalDisplayValue(calculationNotes);
        ReplaceLines(lines);
    }

    public Guid PayrollRunId { get; private set; }

    public Guid EmployeeId { get; private set; }

    public string EmployeeNumber { get; private set; } = string.Empty;

    public string EmployeeNameEnglish { get; private set; } = string.Empty;

    public string EmployeeNameArabic { get; private set; } = string.Empty;

    public Guid PayrollGroupId { get; private set; }

    public string PayrollGroupCode { get; private set; } = string.Empty;

    public string PayrollGroupNameEnglish { get; private set; } = string.Empty;

    public string PayrollGroupNameArabic { get; private set; } = string.Empty;

    public Guid EmployeeSalaryPackageId { get; private set; }

    public Guid? EmploymentContractId { get; private set; }

    public string? ContractNumber { get; private set; }

    public ContractType? ContractType { get; private set; }

    public decimal? ContractBasicSalary { get; private set; }

    public decimal? ContractHousingAllowance { get; private set; }

    public decimal? ContractTransportationAllowance { get; private set; }

    public DateOnly PackageEffectiveFrom { get; private set; }

    public DateOnly? PackageEffectiveTo { get; private set; }

    public decimal TotalEarnings { get; private set; }

    public decimal TotalDeductions { get; private set; }

    public decimal NetPay { get; private set; }

    public string CalculationStatus { get; private set; } = string.Empty;

    public string? CalculationNotes { get; private set; }

    public IReadOnlyCollection<PayrollRunLine> Lines => _lines;

    public static PayrollRunEmployee Create(
        Guid employeeId,
        string employeeNumber,
        string employeeNameEnglish,
        string employeeNameArabic,
        Guid payrollGroupId,
        string payrollGroupCode,
        string payrollGroupNameEnglish,
        string payrollGroupNameArabic,
        Guid employeeSalaryPackageId,
        Guid? employmentContractId,
        string? contractNumber,
        ContractType? contractType,
        decimal? contractBasicSalary,
        decimal? contractHousingAllowance,
        decimal? contractTransportationAllowance,
        DateOnly packageEffectiveFrom,
        DateOnly? packageEffectiveTo,
        IEnumerable<PayrollRunLine> lines,
        string calculationStatus,
        string? calculationNotes)
    {
        return new PayrollRunEmployee(
            employeeId,
            employeeNumber,
            employeeNameEnglish,
            employeeNameArabic,
            payrollGroupId,
            payrollGroupCode,
            payrollGroupNameEnglish,
            payrollGroupNameArabic,
            employeeSalaryPackageId,
            employmentContractId,
            contractNumber,
            contractType,
            contractBasicSalary,
            contractHousingAllowance,
            contractTransportationAllowance,
            packageEffectiveFrom,
            packageEffectiveTo,
            lines,
            calculationStatus,
            calculationNotes);
    }

    private void ReplaceLines(IEnumerable<PayrollRunLine> lines)
    {
        var lineList = lines.ToList();
        if (lineList.Count == 0)
        {
            throw new ArgumentException("Payroll employee result requires at least one payroll line.", nameof(lines));
        }

        _lines.Clear();
        _lines.AddRange(lineList);

        TotalEarnings = _lines
            .Where(line => line.ComponentType == SalaryComponentType.Earning)
            .Sum(line => line.Amount);
        TotalDeductions = _lines
            .Where(line => line.ComponentType == SalaryComponentType.Deduction)
            .Sum(line => line.Amount);
        NetPay = TotalEarnings - TotalDeductions;
    }

    private static void ValidateRequiredId(Guid value, string parameterName)
    {
        if (value == Guid.Empty)
        {
            throw new ArgumentException("Identifier is required.", parameterName);
        }
    }

    private static string? NormalizeOptionalDisplayValue(string? value)
    {
        return string.IsNullOrWhiteSpace(value) ? null : value.Trim();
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
}
