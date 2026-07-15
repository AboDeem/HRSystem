namespace SMIT.HR.Application.Payroll.Dtos;

public sealed record WpsFileGenerationResultDto(
    Guid PayrollRunId,
    bool Created,
    bool ExistingReturned,
    WpsFileDto WpsFile);
