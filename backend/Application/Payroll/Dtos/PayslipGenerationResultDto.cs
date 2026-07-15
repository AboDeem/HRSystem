namespace SMIT.HR.Application.Payroll.Dtos;

public sealed record PayslipGenerationResultDto(
    Guid PayrollRunId,
    int CreatedCount,
    int ExistingCount,
    IReadOnlyCollection<PayslipDto> Payslips);
