using FluentValidation;
using System.Globalization;
using SMIT.HR.Application.Abstractions.Messaging;
using SMIT.HR.Application.Abstractions.Persistence;
using SMIT.HR.Application.Common.Exceptions;
using SMIT.HR.Application.Payroll.Common;
using SMIT.HR.Application.Payroll.Dtos;
using SMIT.HR.Domain.Payroll;
using SMIT.HR.Domain.Payroll.Enums;
using SMIT.HR.Domain.Payroll.PayrollRuns;

namespace SMIT.HR.Application.Payroll.PayrollRuns.Commands.CalculatePayrollRun;

public sealed record CalculatePayrollRunCommand(Guid PayrollRunId) : ICommand<PayrollRunDto>;

public sealed class CalculatePayrollRunCommandValidator : AbstractValidator<CalculatePayrollRunCommand>
{
    public CalculatePayrollRunCommandValidator()
    {
        RuleFor(x => x.PayrollRunId).NotEmpty();
    }
}

public sealed class CalculatePayrollRunCommandHandler : ICommandHandler<CalculatePayrollRunCommand, PayrollRunDto>
{
    private readonly IPayrollPeriodRepository _periodRepository;
    private readonly IPayrollRunCalculationSourceRepository _sourceRepository;
    private readonly IPayrollRunRepository _runRepository;
    private readonly IUnitOfWork _unitOfWork;

    public CalculatePayrollRunCommandHandler(
        IPayrollPeriodRepository periodRepository,
        IPayrollRunCalculationSourceRepository sourceRepository,
        IPayrollRunRepository runRepository,
        IUnitOfWork unitOfWork)
    {
        _periodRepository = periodRepository;
        _sourceRepository = sourceRepository;
        _runRepository = runRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<PayrollRunDto> Handle(CalculatePayrollRunCommand request, CancellationToken cancellationToken)
    {
        var run = await _runRepository.GetByIdAsync(request.PayrollRunId, cancellationToken);
        if (run is null)
        {
            throw new NotFoundException($"Payroll run '{request.PayrollRunId}' was not found.");
        }

        if (run.Status != PayrollRunStatus.Draft)
        {
            throw new ConflictException("Only draft payroll runs can be calculated in this minimal phase.");
        }

        var period = await _periodRepository.GetByIdReadOnlyAsync(run.PayrollPeriodId, cancellationToken);
        if (period is null)
        {
            throw new NotFoundException($"Payroll period '{run.PayrollPeriodId}' was not found.");
        }

        if (period.Status == PayrollPeriodStatus.Closed)
        {
            throw new ConflictException("Closed payroll periods cannot be calculated.");
        }

        var sources = await _sourceRepository.GetSourcesAsync(
            period.StartDate,
            period.EndDate,
            run.PayrollGroupId,
            cancellationToken);

        if (sources.Count == 0)
        {
            throw new ConflictException("No active employee salary packages matched this payroll run scope.");
        }

        ValidateCalculationSources(sources);

        var employeeResults = sources.Select(ToPayrollRunEmployee).ToArray();

        run.Calculate(employeeResults, DateTime.UtcNow);
        _runRepository.MarkCalculationResultsAsAdded(run);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return run.ToDto();
    }

    private static void ValidateCalculationSources(IReadOnlyCollection<PayrollRunCalculationSource> sources)
    {
        var duplicateSalarySources = sources
            .GroupBy(source => source.EmployeeId)
            .Where(group => group.Count() > 1)
            .Select(group => group.First().EmployeeNumber)
            .ToArray();

        if (duplicateSalarySources.Length != 0)
        {
            throw new ConflictException(
                $"Multiple active salary packages matched employees for this payroll period: {string.Join(", ", duplicateSalarySources)}.");
        }

        var multipleContractEmployees = sources
            .Where(source => source.ActiveContractCount > 1)
            .Select(source => source.EmployeeNumber)
            .ToArray();

        if (multipleContractEmployees.Length != 0)
        {
            throw new ConflictException(
                $"Multiple active employment contracts matched employees for this payroll period: {string.Join(", ", multipleContractEmployees)}.");
        }

        foreach (var source in sources)
        {
            if (source.Lines.Count == 0)
            {
                throw new ConflictException(
                    $"Salary package '{source.EmployeeSalaryPackageId}' for employee '{source.EmployeeNumber}' has no calculation lines.");
            }

            var inactiveComponents = source.Lines
                .Where(line => !line.IsSalaryComponentActive)
                .Select(line => line.ComponentCode)
                .ToArray();

            if (inactiveComponents.Length != 0)
            {
                throw new ConflictException(
                    $"Salary package '{source.EmployeeSalaryPackageId}' for employee '{source.EmployeeNumber}' references inactive salary components: {string.Join(", ", inactiveComponents)}.");
            }

            var invalidAmountComponents = source.Lines
                .Where(line => line.Amount < 0)
                .Select(line => line.ComponentCode)
                .ToArray();

            if (invalidAmountComponents.Length != 0)
            {
                throw new ConflictException(
                    $"Salary package '{source.EmployeeSalaryPackageId}' for employee '{source.EmployeeNumber}' has negative component amounts: {string.Join(", ", invalidAmountComponents)}.");
            }

            var invalidSemanticComponents = source.Lines
                .Where(line => !IsComponentSemanticsValid(line.ComponentType, line.ComponentCategory))
                .Select(line => line.ComponentCode)
                .ToArray();

            if (invalidSemanticComponents.Length != 0)
            {
                throw new ConflictException(
                    $"Salary package '{source.EmployeeSalaryPackageId}' for employee '{source.EmployeeNumber}' has inconsistent earning/deduction component semantics: {string.Join(", ", invalidSemanticComponents)}.");
            }

            var basicSalaryCount = source.Lines.Count(line =>
                line.ComponentCategory == SalaryComponentCategory.BasicSalary);

            if (basicSalaryCount == 0)
            {
                throw new ConflictException(
                    $"Salary package '{source.EmployeeSalaryPackageId}' for employee '{source.EmployeeNumber}' is missing a BasicSalary component.");
            }

            if (basicSalaryCount > 1)
            {
                throw new ConflictException(
                    $"Salary package '{source.EmployeeSalaryPackageId}' for employee '{source.EmployeeNumber}' has multiple BasicSalary components.");
            }
        }
    }

    private static bool IsComponentSemanticsValid(
        SalaryComponentType componentType,
        SalaryComponentCategory componentCategory)
    {
        return componentCategory == SalaryComponentCategory.OtherDeduction
            ? componentType == SalaryComponentType.Deduction
            : componentType == SalaryComponentType.Earning;
    }

    private static PayrollRunEmployee ToPayrollRunEmployee(PayrollRunCalculationSource source)
    {
        var lines = source.Lines.Select(line => PayrollRunLine.Create(
            line.SalaryComponentId,
            line.ComponentCode,
            line.ComponentNameEnglish,
            line.ComponentNameArabic,
            line.ComponentType,
            line.ComponentCategory,
            line.Amount));

        return PayrollRunEmployee.Create(
            source.EmployeeId,
            source.EmployeeNumber,
            source.EmployeeNameEnglish,
            source.EmployeeNameArabic,
            source.PayrollGroupId,
            source.PayrollGroupCode,
            source.PayrollGroupNameEnglish,
            source.PayrollGroupNameArabic,
            source.EmployeeSalaryPackageId,
            source.EmploymentContractId,
            source.ContractNumber,
            source.ContractType,
            source.ContractBasicSalary,
            source.ContractHousingAllowance,
            source.ContractTransportationAllowance,
            source.PackageEffectiveFrom,
            source.PackageEffectiveTo,
            lines,
            "Calculated",
            BuildCalculationNotes(source));
    }

    private static string? BuildCalculationNotes(PayrollRunCalculationSource source)
    {
        var notes = new List<string>();

        if (source.ActiveContractCount == 0)
        {
            notes.Add("No active employment contract matched this period; salary package snapshot was used as the deterministic payroll source.");
        }

        var gosiReadinessNote = BuildGosiReadinessNote(source);
        if (gosiReadinessNote is not null)
        {
            notes.Add(gosiReadinessNote);
        }

        return notes.Count == 0 ? null : string.Join(" ", notes);
    }

    private static string? BuildGosiReadinessNote(PayrollRunCalculationSource source)
    {
        if (!source.IsGosiEligible)
        {
            return null;
        }

        var basicSalary = source.Lines.Single(line =>
            line.ComponentCategory == SalaryComponentCategory.BasicSalary).Amount;
        var housingAllowance = source.Lines
            .Where(line => line.ComponentCategory == SalaryComponentCategory.HousingAllowance)
            .Sum(line => line.Amount);
        var otherAllowances = source.Lines
            .Where(line => line.ComponentType == SalaryComponentType.Earning
                           && line.ComponentCategory is not SalaryComponentCategory.BasicSalary
                              and not SalaryComponentCategory.HousingAllowance)
            .Sum(line => line.Amount);

        var gosiResult = GosiCalculator.Calculate(new GosiCalculationInput(
            basicSalary,
            housingAllowance,
            otherAllowances,
            source.IsSaudiNational,
            source.IsGosiEligible));

        return string.Create(
            CultureInfo.InvariantCulture,
            $"GOSI readiness only; not applied to net salary in this phase. Contributory wage: {gosiResult.GosiWage:F2}; employee contribution: {gosiResult.TotalEmployeeDeduction:F2}; employer contribution: {gosiResult.TotalEmployerContribution:F2}.");
    }
}
