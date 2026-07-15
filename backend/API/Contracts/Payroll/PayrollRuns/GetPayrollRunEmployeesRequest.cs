namespace SMIT.HR.API.Contracts.Payroll.PayrollRuns;

public sealed record GetPayrollRunEmployeesRequest(
    int PageNumber = 1,
    int PageSize = 20,
    Guid? EmployeeId = null);
