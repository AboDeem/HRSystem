using SMIT.HR.Domain.Leave.Enums;

namespace SMIT.HR.Application.Leave.Dtos;

public sealed record LeaveRequestDto(
    Guid Id,
    Guid EmployeeId,
    Guid LeaveTypeId,
    DateOnly StartDate,
    DateOnly EndDate,
    decimal TotalDays,
    string? Notes,
    LeaveRequestStatus Status,
    DateTime CreatedAtUtc,
    DateTime? ModifiedAtUtc);
