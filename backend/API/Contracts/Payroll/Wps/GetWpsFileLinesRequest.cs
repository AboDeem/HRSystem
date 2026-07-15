namespace SMIT.HR.API.Contracts.Payroll.Wps;

public sealed record GetWpsFileLinesRequest(
    int PageNumber = 1,
    int PageSize = 20,
    Guid? EmployeeId = null);
