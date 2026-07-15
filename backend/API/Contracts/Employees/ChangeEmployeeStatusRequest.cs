using SMIT.HR.Domain.Employees.Enums;

namespace SMIT.HR.API.Contracts.Employees;

public sealed class ChangeEmployeeStatusRequest
{
    public EmploymentStatus Status { get; init; }

    public DateOnly? TerminationDate { get; init; }
}
