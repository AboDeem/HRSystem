using SMIT.HR.Domain.Common;
using SMIT.HR.Domain.Users.Enums;

namespace SMIT.HR.Domain.Users;

public sealed class AppUser : AuditableEntity
{
    private AppUser()
    {
    }

    private AppUser(
        string username,
        string email,
        string passwordHash,
        string firstName,
        string lastName,
        ApplicationUserRole role,
        Guid? employeeId)
    {
        Username = NormalizeUserName(username);
        Email = NormalizeEmail(email);
        PasswordHash = Require(passwordHash, nameof(passwordHash));
        FirstName = NormalizeDisplayValue(firstName);
        LastName = NormalizeDisplayValue(lastName);
        Role = role;
        EmployeeId = employeeId;
        IsActive = true;
    }

    public string Username { get; private set; } = string.Empty;

    public string Email { get; private set; } = string.Empty;

    public string PasswordHash { get; private set; } = string.Empty;

    public string FirstName { get; private set; } = string.Empty;

    public string LastName { get; private set; } = string.Empty;

    public ApplicationUserRole Role { get; private set; }

    public Guid? EmployeeId { get; private set; }

    public bool IsActive { get; private set; }

    public DateTime? LastLoginAtUtc { get; private set; }

    public string FullName => $"{FirstName} {LastName}".Trim();

    public static AppUser Create(
        string username,
        string email,
        string passwordHash,
        string firstName,
        string lastName,
        ApplicationUserRole role,
        Guid? employeeId)
    {
        return new AppUser(username, email, passwordHash, firstName, lastName, role, employeeId);
    }

    public void UpdatePassword(string passwordHash)
    {
        PasswordHash = Require(passwordHash, nameof(passwordHash));
    }

    public void LinkEmployee(Guid employeeId)
    {
        EmployeeId = employeeId;
    }

    public void RecordSuccessfulLogin(DateTime utcNow)
    {
        LastLoginAtUtc = utcNow;
    }

    public void Activate()
    {
        IsActive = true;
    }

    public void Deactivate()
    {
        IsActive = false;
    }

    private static string NormalizeUserName(string value)
    {
        return Require(value, nameof(value)).Trim().ToLowerInvariant();
    }

    private static string NormalizeEmail(string value)
    {
        return Require(value, nameof(value)).Trim().ToLowerInvariant();
    }

    private static string NormalizeDisplayValue(string value)
    {
        return Require(value, nameof(value)).Trim();
    }

    private static string Require(string value, string paramName)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new ArgumentException("Value is required.", paramName);
        }

        return value;
    }
}
