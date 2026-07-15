using SMIT.HR.Domain.Common;
using SMIT.HR.Domain.EmploymentContracts.Enums;

namespace SMIT.HR.Domain.EmploymentContracts;

public sealed class EmploymentContract : AuditableEntity
{
    private EmploymentContract()
    {
    }

    private EmploymentContract(
        Guid employeeId,
        string contractNumber,
        ContractType contractType,
        DateOnly startDate,
        DateOnly? endDate,
        decimal basicSalary,
        decimal housingAllowance,
        decimal transportationAllowance,
        Guid? jobTitleId,
        Guid? departmentId,
        Guid? branchId,
        string? notes)
    {
        ValidateDates(contractType, startDate, endDate);
        ValidateCompensation(basicSalary, housingAllowance, transportationAllowance);

        EmployeeId = employeeId;
        ContractNumber = NormalizeContractNumber(contractNumber);
        ContractType = contractType;
        StartDate = startDate;
        EndDate = endDate;
        BasicSalary = basicSalary;
        HousingAllowance = housingAllowance;
        TransportationAllowance = transportationAllowance;
        JobTitleId = jobTitleId;
        DepartmentId = departmentId;
        BranchId = branchId;
        Notes = NormalizeOptionalDisplayValue(notes);
        IsActive = true;
    }

    public Guid EmployeeId { get; private set; }

    public string ContractNumber { get; private set; } = string.Empty;

    public ContractType ContractType { get; private set; }

    public DateOnly StartDate { get; private set; }

    public DateOnly? EndDate { get; private set; }

    public decimal BasicSalary { get; private set; }

    public decimal HousingAllowance { get; private set; }

    public decimal TransportationAllowance { get; private set; }

    public Guid? JobTitleId { get; private set; }

    public Guid? DepartmentId { get; private set; }

    public Guid? BranchId { get; private set; }

    public bool IsActive { get; private set; }

    public string? Notes { get; private set; }

    public static EmploymentContract Create(
        Guid employeeId,
        string contractNumber,
        ContractType contractType,
        DateOnly startDate,
        DateOnly? endDate,
        decimal basicSalary,
        decimal housingAllowance,
        decimal transportationAllowance,
        Guid? jobTitleId,
        Guid? departmentId,
        Guid? branchId,
        string? notes)
    {
        return new EmploymentContract(
            employeeId,
            contractNumber,
            contractType,
            startDate,
            endDate,
            basicSalary,
            housingAllowance,
            transportationAllowance,
            jobTitleId,
            departmentId,
            branchId,
            notes);
    }

    public void UpdateDetails(
        string contractNumber,
        ContractType contractType,
        DateOnly startDate,
        DateOnly? endDate,
        decimal basicSalary,
        decimal housingAllowance,
        decimal transportationAllowance,
        Guid? jobTitleId,
        Guid? departmentId,
        Guid? branchId,
        string? notes)
    {
        ValidateDates(contractType, startDate, endDate);
        ValidateCompensation(basicSalary, housingAllowance, transportationAllowance);

        ContractNumber = NormalizeContractNumber(contractNumber);
        ContractType = contractType;
        StartDate = startDate;
        EndDate = endDate;
        BasicSalary = basicSalary;
        HousingAllowance = housingAllowance;
        TransportationAllowance = transportationAllowance;
        JobTitleId = jobTitleId;
        DepartmentId = departmentId;
        BranchId = branchId;
        Notes = NormalizeOptionalDisplayValue(notes);
    }

    public void Activate()
    {
        IsActive = true;
    }

    public void Deactivate()
    {
        IsActive = false;
    }

    private static void ValidateDates(ContractType contractType, DateOnly startDate, DateOnly? endDate)
    {
        if ((contractType == ContractType.FixedTerm || contractType == ContractType.Temporary)
            && endDate is null)
        {
            throw new ArgumentException("Fixed-term and temporary contracts require an end date.", nameof(endDate));
        }

        if (contractType == ContractType.Indefinite && endDate.HasValue)
        {
            throw new ArgumentException("Indefinite contracts must not have an end date.", nameof(endDate));
        }

        if (endDate.HasValue && endDate.Value < startDate)
        {
            throw new ArgumentException("Contract end date cannot be earlier than start date.", nameof(endDate));
        }
    }

    private static void ValidateCompensation(
        decimal basicSalary,
        decimal housingAllowance,
        decimal transportationAllowance)
    {
        if (basicSalary < 0 || housingAllowance < 0 || transportationAllowance < 0)
        {
            throw new ArgumentException("Contract salary values cannot be negative.");
        }
    }

    private static string NormalizeContractNumber(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new ArgumentException("Contract number is required.", nameof(value));
        }

        return value.Trim().ToUpperInvariant();
    }

    private static string? NormalizeOptionalDisplayValue(string? value)
    {
        return string.IsNullOrWhiteSpace(value) ? null : value.Trim();
    }
}
