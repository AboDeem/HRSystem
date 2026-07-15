using SMIT.HR.Domain.Payroll.Enums;

namespace SMIT.HR.Application.Payroll.Common;

public sealed record PayrollRunCalculationSource(
    Guid EmployeeId,
    string EmployeeNumber,
    string EmployeeNameEnglish,
    string EmployeeNameArabic,
    Guid PayrollGroupId,
    string PayrollGroupCode,
    string PayrollGroupNameEnglish,
    string PayrollGroupNameArabic,
    Guid EmployeeSalaryPackageId,
    Guid? EmploymentContractId,
    string? ContractNumber,
    SMIT.HR.Domain.EmploymentContracts.Enums.ContractType? ContractType,
    decimal? ContractBasicSalary,
    decimal? ContractHousingAllowance,
    decimal? ContractTransportationAllowance,
    bool IsSaudiNational,
    bool IsGosiEligible,
    int ActiveContractCount,
    DateOnly PackageEffectiveFrom,
    DateOnly? PackageEffectiveTo,
    IReadOnlyCollection<PayrollRunCalculationLineSource> Lines);

public sealed record PayrollRunCalculationLineSource(
    Guid SalaryComponentId,
    string ComponentCode,
    string ComponentNameEnglish,
    string ComponentNameArabic,
    SalaryComponentType ComponentType,
    SalaryComponentCategory ComponentCategory,
    bool IsSalaryComponentActive,
    decimal Amount);
