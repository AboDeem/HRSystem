namespace SMIT.HR.Domain.Employees.ValueObjects;

public sealed class LocalizedName
{
    private LocalizedName()
    {
    }

    public LocalizedName(string english, string arabic)
    {
        if (string.IsNullOrWhiteSpace(english))
        {
            throw new ArgumentException("English name is required.", nameof(english));
        }

        if (string.IsNullOrWhiteSpace(arabic))
        {
            throw new ArgumentException("Arabic name is required.", nameof(arabic));
        }

        English = english.Trim();
        Arabic = arabic.Trim();
    }

    public string English { get; private set; } = string.Empty;

    public string Arabic { get; private set; } = string.Empty;
}
