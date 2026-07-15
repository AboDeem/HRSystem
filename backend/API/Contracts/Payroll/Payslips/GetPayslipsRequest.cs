namespace SMIT.HR.API.Contracts.Payroll.Payslips;

public sealed record GetPayslipsRequest(
    int PageNumber = 1,
    int PageSize = 20,
    Guid? PayrollRunId = null,
    Guid? EmployeeId = null);
