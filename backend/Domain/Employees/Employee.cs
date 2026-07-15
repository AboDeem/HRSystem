using SMIT.HR.Domain.Common;
using SMIT.HR.Domain.Employees.Enums;
using SMIT.HR.Domain.Employees.ValueObjects;

namespace SMIT.HR.Domain.Employees;

// Employee aggregate root that owns HR identity, employment, and compliance data.
// Aggregate للموظف يملك بيانات الهوية والتوظيف والامتثال.
public sealed class Employee : AuditableEntity
{
    // Required by EF Core when materializing the aggregate from the database.
    // مطلوب من EF Core عند إنشاء الكيان من قاعدة البيانات.
    private Employee()
    {
    }

    private Employee(
        string employeeNumber,
        LocalizedName fullName,
        NationalIdentifier identityDocument,
        EmployeeBankAccount bankAccount,
        DateOnly dateOfBirth,
        DateOnly hireDate,
        Gender gender,
        bool isSaudiNational,
        bool isGosiEligible,
        string workEmail,
        string? personalEmail,
        string mobileNumber,
        string departmentCode,
        string departmentName,
        string jobTitle,
        string? workLocation,
        Guid? managerEmployeeId,
        Guid? departmentId,
        Guid? branchId,
        Guid? jobTitleId)
    {
        EmployeeNumber = NormalizeIdentifier(employeeNumber);
        FullName = fullName;
        IdentityDocument = identityDocument;
        BankAccount = bankAccount;
        DateOfBirth = dateOfBirth;
        HireDate = hireDate;
        Gender = gender;
        IsSaudiNational = isSaudiNational;
        IsGosiEligible = isGosiEligible;
        WorkEmail = NormalizeEmail(workEmail);
        PersonalEmail = NormalizeOptionalEmail(personalEmail);
        MobileNumber = NormalizeIdentifier(mobileNumber);
        DepartmentCode = NormalizeIdentifier(departmentCode);
        DepartmentName = NormalizeDisplayValue(departmentName);
        JobTitle = NormalizeDisplayValue(jobTitle);
        WorkLocation = NormalizeOptionalDisplayValue(workLocation);
        ManagerEmployeeId = managerEmployeeId;
        DepartmentId = departmentId;
        BranchId = branchId;
        JobTitleId = jobTitleId;
        Status = EmploymentStatus.Draft;
    }

    public string EmployeeNumber { get; private set; } = string.Empty;

    public LocalizedName FullName { get; private set; } = null!;

    public NationalIdentifier IdentityDocument { get; private set; } = null!;

    public EmployeeBankAccount BankAccount { get; private set; } = null!;

    public DateOnly DateOfBirth { get; private set; }

    public DateOnly HireDate { get; private set; }

    public DateOnly? TerminationDate { get; private set; }

    public Gender Gender { get; private set; }

    public bool IsSaudiNational { get; private set; }

    public bool IsGosiEligible { get; private set; }

    public string WorkEmail { get; private set; } = string.Empty;

    public string? PersonalEmail { get; private set; }

    public string MobileNumber { get; private set; } = string.Empty;

    public string DepartmentCode { get; private set; } = string.Empty;

    public string DepartmentName { get; private set; } = string.Empty;

    public string JobTitle { get; private set; } = string.Empty;

    public string? WorkLocation { get; private set; }

    public Guid? ManagerEmployeeId { get; private set; }

    public Guid? DepartmentId { get; private set; }

    public Guid? BranchId { get; private set; }

    public Guid? JobTitleId { get; private set; }

    public EmploymentStatus Status { get; private set; }

    // Factory method keeps creation invariants inside the domain layer.
    // دالة الإنشاء تحفظ قواعد إنشاء الموظف داخل طبقة الدومين.
    public static Employee Create(
        string employeeNumber,
        LocalizedName fullName,
        NationalIdentifier identityDocument,
        EmployeeBankAccount bankAccount,
        DateOnly dateOfBirth,
        DateOnly hireDate,
        Gender gender,
        bool isSaudiNational,
        bool isGosiEligible,
        string workEmail,
        string? personalEmail,
        string mobileNumber,
        string departmentCode,
        string departmentName,
        string jobTitle,
        string? workLocation,
        Guid? managerEmployeeId,
        Guid? departmentId,
        Guid? branchId,
        Guid? jobTitleId)
    {
        ValidateEmploymentDates(dateOfBirth, hireDate);

        return new Employee(
            employeeNumber,
            fullName,
            identityDocument,
            bankAccount,
            dateOfBirth,
            hireDate,
            gender,
            isSaudiNational,
            isGosiEligible,
            workEmail,
            personalEmail,
            mobileNumber,
            departmentCode,
            departmentName,
            jobTitle,
            workLocation,
            managerEmployeeId,
            departmentId,
            branchId,
            jobTitleId);
    }

    public void UpdateEmployeeNumber(string employeeNumber)
    {
        EmployeeNumber = NormalizeIdentifier(employeeNumber);
    }

    // Profile updates reuse domain validation before changing state.
    // تحديث الملف الشخصي يعيد استخدام تحقق الدومين قبل تغيير الحالة.
    public void UpdateProfile(
        LocalizedName fullName,
        NationalIdentifier identityDocument,
        EmployeeBankAccount bankAccount,
        DateOnly dateOfBirth,
        DateOnly hireDate,
        Gender gender,
        bool isSaudiNational,
        bool isGosiEligible,
        string workEmail,
        string? personalEmail,
        string mobileNumber,
        string departmentCode,
        string departmentName,
        string jobTitle,
        string? workLocation,
        Guid? managerEmployeeId,
        Guid? departmentId,
        Guid? branchId,
        Guid? jobTitleId)
    {
        ValidateEmploymentDates(dateOfBirth, hireDate);

        if (TerminationDate is not null && hireDate > TerminationDate)
        {
            throw new InvalidOperationException("Hire date cannot be later than the termination date.");
        }

        ValidateManager(managerEmployeeId);

        FullName = fullName;
        IdentityDocument = identityDocument;
        BankAccount = bankAccount;
        DateOfBirth = dateOfBirth;
        HireDate = hireDate;
        Gender = gender;
        IsSaudiNational = isSaudiNational;
        IsGosiEligible = isGosiEligible;
        WorkEmail = NormalizeEmail(workEmail);
        PersonalEmail = NormalizeOptionalEmail(personalEmail);
        MobileNumber = NormalizeIdentifier(mobileNumber);
        DepartmentCode = NormalizeIdentifier(departmentCode);
        DepartmentName = NormalizeDisplayValue(departmentName);
        JobTitle = NormalizeDisplayValue(jobTitle);
        WorkLocation = NormalizeOptionalDisplayValue(workLocation);
        ManagerEmployeeId = managerEmployeeId;
        DepartmentId = departmentId;
        BranchId = branchId;
        JobTitleId = jobTitleId;
    }

    public void AssignManager(Guid? managerEmployeeId)
    {
        ValidateManager(managerEmployeeId);
        ManagerEmployeeId = managerEmployeeId;
    }

    // Status changes enforce termination-date rules close to the aggregate.
    // تغيير الحالة يطبق قواعد تاريخ الإنهاء داخل الـ aggregate.
    public void ChangeStatus(EmploymentStatus status, DateOnly? terminationDate = null)
    {
        if (status == EmploymentStatus.Terminated && terminationDate is null)
        {
            throw new InvalidOperationException("Termination date is required when terminating an employee.");
        }

        if (terminationDate is not null && terminationDate < HireDate)
        {
            throw new InvalidOperationException("Termination date cannot be earlier than hire date.");
        }

        Status = status;
        TerminationDate = status == EmploymentStatus.Terminated ? terminationDate : null;
    }

    // Employment dates are validated here so all use cases share the same rule.
    // يتم التحقق من تواريخ التوظيف هنا لتستخدم كل الحالات نفس القاعدة.
    private static void ValidateEmploymentDates(DateOnly dateOfBirth, DateOnly hireDate)
    {
        if (hireDate <= dateOfBirth)
        {
            throw new ArgumentException("Hire date must be later than date of birth.", nameof(hireDate));
        }
    }

    private void ValidateManager(Guid? managerEmployeeId)
    {
        if (managerEmployeeId.HasValue && managerEmployeeId.Value == Id)
        {
            throw new InvalidOperationException("Manager cannot be the employee themself.");
        }
    }

    // Normalization helpers keep stored identifiers and emails consistent.
    // دوال التطبيع تحافظ على اتساق المعرّفات والبريد المخزن.
    private static string NormalizeIdentifier(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new ArgumentException("Value is required.", nameof(value));
        }

        return value.Trim().ToUpperInvariant();
    }

    private static string NormalizeDisplayValue(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new ArgumentException("Value is required.", nameof(value));
        }

        return value.Trim();
    }

    private static string? NormalizeOptionalDisplayValue(string? value)
    {
        return string.IsNullOrWhiteSpace(value) ? null : value.Trim();
    }

    private static string NormalizeEmail(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new ArgumentException("Email is required.", nameof(value));
        }

        return value.Trim().ToLowerInvariant();
    }

    private static string? NormalizeOptionalEmail(string? value)
    {
        return string.IsNullOrWhiteSpace(value) ? null : value.Trim().ToLowerInvariant();
    }
}
