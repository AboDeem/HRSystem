using SMIT.HR.Domain.Common;

namespace SMIT.HR.Domain.Employees.Documents;

public sealed class EmployeeDocument : AuditableEntity
{
    private EmployeeDocument()
    {
    }

    private EmployeeDocument(
        Guid employeeId,
        EmployeeDocumentType documentType,
        string referenceNumber,
        DateOnly? issueDate,
        DateOnly? expiryDate,
        string? issuingAuthority,
        string? notes,
        string? fileName,
        string? filePath,
        string? storageReference)
    {
        ValidateEmployeeId(employeeId);

        EmployeeId = employeeId;
        IsActive = true;

        UpdateDetails(
            documentType,
            referenceNumber,
            issueDate,
            expiryDate,
            issuingAuthority,
            notes,
            fileName,
            filePath,
            storageReference,
            isActive: true);
    }

    public Guid EmployeeId { get; private set; }

    public EmployeeDocumentType DocumentType { get; private set; }

    public string ReferenceNumber { get; private set; } = string.Empty;

    public DateOnly? IssueDate { get; private set; }

    public DateOnly? ExpiryDate { get; private set; }

    public string? IssuingAuthority { get; private set; }

    public string? Notes { get; private set; }

    public string? FileName { get; private set; }

    public string? FilePath { get; private set; }

    public string? StorageReference { get; private set; }

    public bool IsActive { get; private set; }

    public static EmployeeDocument Create(
        Guid employeeId,
        EmployeeDocumentType documentType,
        string referenceNumber,
        DateOnly? issueDate,
        DateOnly? expiryDate,
        string? issuingAuthority,
        string? notes,
        string? fileName,
        string? filePath,
        string? storageReference)
    {
        return new EmployeeDocument(
            employeeId,
            documentType,
            referenceNumber,
            issueDate,
            expiryDate,
            issuingAuthority,
            notes,
            fileName,
            filePath,
            storageReference);
    }

    public void UpdateDetails(
        EmployeeDocumentType documentType,
        string referenceNumber,
        DateOnly? issueDate,
        DateOnly? expiryDate,
        string? issuingAuthority,
        string? notes,
        string? fileName,
        string? filePath,
        string? storageReference,
        bool isActive)
    {
        ValidateDates(issueDate, expiryDate);

        DocumentType = documentType;
        ReferenceNumber = NormalizeReference(referenceNumber);
        IssueDate = issueDate;
        ExpiryDate = expiryDate;
        IssuingAuthority = NormalizeOptionalDisplayValue(issuingAuthority);
        Notes = NormalizeOptionalDisplayValue(notes);
        FileName = NormalizeOptionalDisplayValue(fileName);
        FilePath = NormalizeOptionalDisplayValue(filePath);
        StorageReference = NormalizeOptionalDisplayValue(storageReference);
        IsActive = isActive;
    }

    public void Activate()
    {
        IsActive = true;
    }

    public void Deactivate()
    {
        IsActive = false;
    }

    private static void ValidateEmployeeId(Guid employeeId)
    {
        if (employeeId == Guid.Empty)
        {
            throw new ArgumentException("Employee id is required.", nameof(employeeId));
        }
    }

    private static void ValidateDates(DateOnly? issueDate, DateOnly? expiryDate)
    {
        if (issueDate.HasValue && expiryDate.HasValue && expiryDate.Value < issueDate.Value)
        {
            throw new ArgumentException("Expiry date cannot be earlier than issue date.", nameof(expiryDate));
        }
    }

    private static string NormalizeReference(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new ArgumentException("Document reference number is required.", nameof(value));
        }

        return value.Trim().ToUpperInvariant();
    }

    private static string? NormalizeOptionalDisplayValue(string? value)
    {
        return string.IsNullOrWhiteSpace(value) ? null : value.Trim();
    }
}
