using SMIT.HR.Application.Common.Models;
using SMIT.HR.Application.Leave.Dtos;
using SMIT.HR.Domain.Leave;

namespace SMIT.HR.Application.Leave.Common;

internal static class LeaveMappings
{
    public static LeaveTypeDto ToDto(this LeaveType leaveType)
    {
        return new LeaveTypeDto(
            leaveType.Id,
            leaveType.Code,
            leaveType.NameEnglish,
            leaveType.NameArabic,
            leaveType.Category,
            leaveType.IsPaid,
            leaveType.RequiresBalance,
            leaveType.AllowNegativeBalance,
            leaveType.MaxNegativeBalanceDays,
            leaveType.Description,
            leaveType.IsActive,
            leaveType.CreatedAtUtc,
            leaveType.ModifiedAtUtc);
    }

    public static LeaveBalanceDto ToDto(this LeaveBalance balance)
    {
        return new LeaveBalanceDto(
            balance.Id,
            balance.EmployeeId,
            balance.LeaveTypeId,
            balance.Year,
            balance.OpeningBalanceDays,
            balance.AccruedBalanceDays,
            balance.UsedBalanceDays,
            balance.AdjustmentBalanceDays,
            balance.AvailableBalanceDays,
            balance.CreatedAtUtc,
            balance.ModifiedAtUtc);
    }

    public static LeaveRequestDto ToDto(this LeaveRequest request)
    {
        return new LeaveRequestDto(
            request.Id,
            request.EmployeeId,
            request.LeaveTypeId,
            request.StartDate,
            request.EndDate,
            request.TotalDays,
            request.Notes,
            request.Status,
            request.CreatedAtUtc,
            request.ModifiedAtUtc);
    }

    public static HolidayDto ToDto(this Holiday holiday)
    {
        return new HolidayDto(
            holiday.Id,
            holiday.Code,
            holiday.NameEnglish,
            holiday.NameArabic,
            holiday.Date,
            holiday.Description,
            holiday.IsActive,
            holiday.CreatedAtUtc,
            holiday.ModifiedAtUtc);
    }

    public static PagedResult<LeaveTypeDto> ToDtoResult(this PagedResult<LeaveType> leaveTypes)
    {
        return new PagedResult<LeaveTypeDto>(
            leaveTypes.Items.Select(ToDto).ToArray(),
            leaveTypes.TotalCount,
            leaveTypes.PageNumber,
            leaveTypes.PageSize);
    }

    public static PagedResult<LeaveBalanceDto> ToDtoResult(this PagedResult<LeaveBalance> balances)
    {
        return new PagedResult<LeaveBalanceDto>(
            balances.Items.Select(ToDto).ToArray(),
            balances.TotalCount,
            balances.PageNumber,
            balances.PageSize);
    }

    public static PagedResult<LeaveRequestDto> ToDtoResult(this PagedResult<LeaveRequest> requests)
    {
        return new PagedResult<LeaveRequestDto>(
            requests.Items.Select(ToDto).ToArray(),
            requests.TotalCount,
            requests.PageNumber,
            requests.PageSize);
    }

    public static PagedResult<HolidayDto> ToDtoResult(this PagedResult<Holiday> holidays)
    {
        return new PagedResult<HolidayDto>(
            holidays.Items.Select(ToDto).ToArray(),
            holidays.TotalCount,
            holidays.PageNumber,
            holidays.PageSize);
    }
}
