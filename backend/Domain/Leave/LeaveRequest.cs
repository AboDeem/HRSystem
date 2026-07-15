using SMIT.HR.Domain.Common;
using SMIT.HR.Domain.Leave.Enums;

namespace SMIT.HR.Domain.Leave;

public sealed class LeaveRequest : AuditableEntity
{
    private LeaveRequest()
    {
    }

    private LeaveRequest(
        Guid employeeId,
        Guid leaveTypeId,
        DateOnly startDate,
        DateOnly endDate,
        decimal totalDays,
        string? notes)
    {
        ValidateId(employeeId, nameof(employeeId));
        ValidateId(leaveTypeId, nameof(leaveTypeId));
        ValidateDates(startDate, endDate);
        ValidateTotalDays(totalDays);

        EmployeeId = employeeId;
        LeaveTypeId = leaveTypeId;
        StartDate = startDate;
        EndDate = endDate;
        TotalDays = totalDays;
        Notes = NormalizeOptionalDisplayValue(notes);
        Status = LeaveRequestStatus.Draft;
    }

    public Guid EmployeeId { get; private set; }
    public Guid LeaveTypeId { get; private set; }
    public DateOnly StartDate { get; private set; }
    public DateOnly EndDate { get; private set; }
    public decimal TotalDays { get; private set; }
    public string? Notes { get; private set; }
    public LeaveRequestStatus Status { get; private set; }

    public static LeaveRequest Create(
        Guid employeeId,
        Guid leaveTypeId,
        DateOnly startDate,
        DateOnly endDate,
        decimal totalDays,
        string? notes)
    {
        return new LeaveRequest(employeeId, leaveTypeId, startDate, endDate, totalDays, notes);
    }

    public bool Overlaps(DateOnly startDate, DateOnly endDate)
    {
        return StartDate <= endDate && startDate <= EndDate;
    }

    private static void ValidateId(Guid id, string parameterName)
    {
        if (id == Guid.Empty)
        {
            throw new ArgumentException("Identifier is required.", parameterName);
        }
    }

    private static void ValidateDates(DateOnly startDate, DateOnly endDate)
    {
        if (endDate < startDate)
        {
            throw new ArgumentException("Leave end date cannot be earlier than start date.", nameof(endDate));
        }
    }

    private static void ValidateTotalDays(decimal totalDays)
    {
        if (totalDays <= 0)
        {
            throw new ArgumentException("Total leave days must be greater than zero.", nameof(totalDays));
        }
    }

    private static string? NormalizeOptionalDisplayValue(string? value)
    {
        return string.IsNullOrWhiteSpace(value) ? null : value.Trim();
    }
}
