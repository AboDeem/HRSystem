namespace SMIT.HR.API.Contracts.Attendance.Justifications;

public sealed class GetAttendanceJustificationsRequest
{
    public int PageNumber { get; init; } = 1;

    public int PageSize { get; init; } = 20;

    public Guid? EmployeeId { get; init; }

    public DateOnly? WorkDateFrom { get; init; }

    public DateOnly? WorkDateTo { get; init; }
}
