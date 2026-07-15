using FluentValidation;
using SMIT.HR.Application.Abstractions.Messaging;
using SMIT.HR.Application.Abstractions.Persistence;
using SMIT.HR.Application.Common.Models;
using SMIT.HR.Application.EmploymentContracts.Common;
using SMIT.HR.Application.EmploymentContracts.Dtos;

namespace SMIT.HR.Application.EmploymentContracts.Queries.GetEmploymentContracts;

public sealed record GetEmploymentContractsQuery(
    int PageNumber = 1,
    int PageSize = 20,
    string? Search = null,
    Guid? EmployeeId = null,
    bool IncludeInactive = false) : IQuery<PagedResult<EmploymentContractDto>>;

public sealed class GetEmploymentContractsQueryValidator : AbstractValidator<GetEmploymentContractsQuery>
{
    public GetEmploymentContractsQueryValidator()
    {
        RuleFor(x => x.PageNumber).GreaterThan(0);
        RuleFor(x => x.PageSize).InclusiveBetween(1, 100);
        RuleFor(x => x.Search).MaximumLength(100).When(x => !string.IsNullOrWhiteSpace(x.Search));
        RuleFor(x => x.EmployeeId).NotEqual(Guid.Empty).When(x => x.EmployeeId.HasValue);
    }
}

public sealed class GetEmploymentContractsQueryHandler
    : IQueryHandler<GetEmploymentContractsQuery, PagedResult<EmploymentContractDto>>
{
    private readonly IEmploymentContractRepository _contractRepository;

    public GetEmploymentContractsQueryHandler(IEmploymentContractRepository contractRepository)
    {
        _contractRepository = contractRepository;
    }

    public async Task<PagedResult<EmploymentContractDto>> Handle(
        GetEmploymentContractsQuery request,
        CancellationToken cancellationToken)
    {
        var filter = new EmploymentContractFilter(
            request.PageNumber,
            request.PageSize,
            request.Search,
            request.EmployeeId,
            request.IncludeInactive);

        var pagedContracts = await _contractRepository.GetPagedAsync(filter, cancellationToken);
        return pagedContracts.ToDtoResult();
    }
}
