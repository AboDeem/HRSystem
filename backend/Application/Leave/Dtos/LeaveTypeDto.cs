using SMIT.HR.Domain.Leave.Enums;

namespace SMIT.HR.Application.Leave.Dtos;

public sealed record LeaveTypeDto(
    Guid Id,
    string Code,
    string NameEnglish,
    string NameArabic,
    LeaveCategory Category,
    bool IsPaid,
    bool RequiresBalance,
    bool AllowNegativeBalance,
    decimal MaxNegativeBalanceDays,
    string? Description,
    bool IsActive,
    DateTime CreatedAtUtc,
    DateTime? ModifiedAtUtc);
