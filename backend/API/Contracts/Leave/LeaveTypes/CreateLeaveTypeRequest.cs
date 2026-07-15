using SMIT.HR.Domain.Leave.Enums;

namespace SMIT.HR.API.Contracts.Leave.LeaveTypes;

public sealed record CreateLeaveTypeRequest(
    string Code,
    string NameEnglish,
    string NameArabic,
    LeaveCategory Category,
    bool IsPaid,
    bool RequiresBalance,
    bool AllowNegativeBalance,
    decimal MaxNegativeBalanceDays,
    string? Description);
