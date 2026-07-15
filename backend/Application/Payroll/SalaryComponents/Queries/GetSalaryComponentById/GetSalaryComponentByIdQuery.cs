using FluentValidation;
using SMIT.HR.Application.Abstractions.Messaging;
using SMIT.HR.Application.Abstractions.Persistence;
using SMIT.HR.Application.Common.Exceptions;
using SMIT.HR.Application.Payroll.Common;
using SMIT.HR.Application.Payroll.Dtos;

namespace SMIT.HR.Application.Payroll.SalaryComponents.Queries.GetSalaryComponentById;

public sealed record GetSalaryComponentByIdQuery(Guid ComponentId) : IQuery<SalaryComponentDto>;

public sealed class GetSalaryComponentByIdQueryValidator : AbstractValidator<GetSalaryComponentByIdQuery>
{
    public GetSalaryComponentByIdQueryValidator()
    {
        RuleFor(x => x.ComponentId).NotEmpty();
    }
}

public sealed class GetSalaryComponentByIdQueryHandler
    : IQueryHandler<GetSalaryComponentByIdQuery, SalaryComponentDto>
{
    private readonly ISalaryComponentRepository _componentRepository;

    public GetSalaryComponentByIdQueryHandler(ISalaryComponentRepository componentRepository)
    {
        _componentRepository = componentRepository;
    }

    public async Task<SalaryComponentDto> Handle(
        GetSalaryComponentByIdQuery request,
        CancellationToken cancellationToken)
    {
        var component = await _componentRepository.GetByIdReadOnlyAsync(request.ComponentId, cancellationToken);
        if (component is null)
        {
            throw new NotFoundException($"Salary component '{request.ComponentId}' was not found.");
        }

        return component.ToDto();
    }
}
