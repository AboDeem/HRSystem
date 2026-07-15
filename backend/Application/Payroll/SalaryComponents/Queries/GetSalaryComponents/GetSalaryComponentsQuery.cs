using FluentValidation;
using SMIT.HR.Application.Abstractions.Messaging;
using SMIT.HR.Application.Abstractions.Persistence;
using SMIT.HR.Application.Common.Models;
using SMIT.HR.Application.Payroll.Common;
using SMIT.HR.Application.Payroll.Dtos;
using SMIT.HR.Domain.Payroll.Enums;

namespace SMIT.HR.Application.Payroll.SalaryComponents.Queries.GetSalaryComponents;

public sealed record GetSalaryComponentsQuery(
    int PageNumber = 1,
    int PageSize = 20,
    string? Search = null,
    SalaryComponentType? Type = null,
    SalaryComponentCategory? Category = null,
    bool IncludeInactive = false) : IQuery<PagedResult<SalaryComponentDto>>;

public sealed class GetSalaryComponentsQueryValidator : AbstractValidator<GetSalaryComponentsQuery>
{
    public GetSalaryComponentsQueryValidator()
    {
        RuleFor(x => x.PageNumber).GreaterThan(0);
        RuleFor(x => x.PageSize).InclusiveBetween(1, 100);
        RuleFor(x => x.Search).MaximumLength(100).When(x => !string.IsNullOrWhiteSpace(x.Search));
        RuleFor(x => x.Type).IsInEnum().When(x => x.Type.HasValue);
        RuleFor(x => x.Category).IsInEnum().When(x => x.Category.HasValue);
    }
}

public sealed class GetSalaryComponentsQueryHandler
    : IQueryHandler<GetSalaryComponentsQuery, PagedResult<SalaryComponentDto>>
{
    private readonly ISalaryComponentRepository _componentRepository;

    public GetSalaryComponentsQueryHandler(ISalaryComponentRepository componentRepository)
    {
        _componentRepository = componentRepository;
    }

    public async Task<PagedResult<SalaryComponentDto>> Handle(
        GetSalaryComponentsQuery request,
        CancellationToken cancellationToken)
    {
        var filter = new SalaryComponentFilter(
            request.PageNumber,
            request.PageSize,
            request.Search,
            request.Type,
            request.Category,
            request.IncludeInactive);

        var components = await _componentRepository.GetPagedAsync(filter, cancellationToken);
        return components.ToDtoResult();
    }
}
