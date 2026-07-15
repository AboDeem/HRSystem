using SMIT.HR.Domain.Employees.Enums;

namespace SMIT.HR.Domain.Employees.ValueObjects;

public sealed class NationalIdentifier
{
    private NationalIdentifier()
    {
    }

    public NationalIdentifier(DocumentType documentType, string number)
    {
        if (string.IsNullOrWhiteSpace(number))
        {
            throw new ArgumentException("Document number is required.", nameof(number));
        }

        DocumentType = documentType;
        Number = Normalize(number);
    }

    public DocumentType DocumentType { get; private set; }

    public string Number { get; private set; } = string.Empty;

    private static string Normalize(string value)
    {
        return value.Trim().ToUpperInvariant();
    }
}
