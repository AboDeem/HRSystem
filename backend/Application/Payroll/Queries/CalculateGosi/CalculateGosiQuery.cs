using FluentValidation;
using SMIT.HR.Application.Abstractions.Messaging;
using SMIT.HR.Application.Payroll.Common;
using SMIT.HR.Application.Payroll.Dtos;
using SMIT.HR.Domain.Payroll;

namespace SMIT.HR.Application.Payroll.Queries.CalculateGosi;

public sealed record CalculateGosiQuery(
    decimal BasicSalary,
    decimal HousingAllowance,
    decimal OtherAllowances,
    bool IsSaudiNational,
    bool IsGosiEligible) : IQuery<GosiCalculationResultDto>;

public sealed class CalculateGosiQueryValidator : AbstractValidator<CalculateGosiQuery>
{
    public CalculateGosiQueryValidator()
    {
        RuleFor(x => x.BasicSalary).GreaterThanOrEqualTo(0).LessThanOrEqualTo(1_000_000);
        RuleFor(x => x.HousingAllowance).GreaterThanOrEqualTo(0).LessThanOrEqualTo(1_000_000);
        RuleFor(x => x.OtherAllowances).GreaterThanOrEqualTo(0).LessThanOrEqualTo(1_000_000);
    }
}

public sealed class CalculateGosiQueryHandler : IQueryHandler<CalculateGosiQuery, GosiCalculationResultDto>
{
    public Task<GosiCalculationResultDto> Handle(CalculateGosiQuery request, CancellationToken cancellationToken)
    {
        var domainInput = new GosiCalculationInput(
            request.BasicSalary,
            request.HousingAllowance,
            request.OtherAllowances,
            request.IsSaudiNational,
            request.IsGosiEligible);

        var result = GosiCalculator.Calculate(domainInput);
        return Task.FromResult(result.ToDto());
    }
}
