namespace SMIT.HR.Domain.Employees.ValueObjects;

public sealed class EmployeeBankAccount
{
    private EmployeeBankAccount()
    {
    }

    public EmployeeBankAccount(string bankName, string iban)
    {
        if (string.IsNullOrWhiteSpace(bankName))
        {
            throw new ArgumentException("Bank name is required.", nameof(bankName));
        }

        if (string.IsNullOrWhiteSpace(iban))
        {
            throw new ArgumentException("IBAN is required.", nameof(iban));
        }

        BankName = bankName.Trim();
        Iban = NormalizeIban(iban);
    }

    public string BankName { get; private set; } = string.Empty;

    public string Iban { get; private set; } = string.Empty;

    private static string NormalizeIban(string value)
    {
        return value.Replace(" ", string.Empty, StringComparison.Ordinal)
            .Trim()
            .ToUpperInvariant();
    }
}
