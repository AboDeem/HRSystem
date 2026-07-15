using FluentValidation;
using SMIT.HR.Application.Abstractions.Messaging;
using SMIT.HR.Application.Abstractions.Persistence;
using SMIT.HR.Application.Common.Models;
using SMIT.HR.Application.Organization.Common;
using SMIT.HR.Application.Organization.Dtos;

namespace SMIT.HR.Application.Organization.Branches.Queries.GetBranches;

public sealed record GetBranchesQuery(
    int PageNumber = 1,
    int PageSize = 20,
    string? Search = null,
    bool IncludeInactive = false) : IQuery<PagedResult<BranchDto>>;

public sealed class GetBranchesQueryValidator : AbstractValidator<GetBranchesQuery>
{
    public GetBranchesQueryValidator()
    {
        RuleFor(x => x.PageNumber).GreaterThan(0);
        RuleFor(x => x.PageSize).InclusiveBetween(1, 100);
        RuleFor(x => x.Search).MaximumLength(100).When(x => !string.IsNullOrWhiteSpace(x.Search));
    }
}

public sealed class GetBranchesQueryHandler : IQueryHandler<GetBranchesQuery, PagedResult<BranchDto>>
{
    private readonly IBranchRepository _branchRepository;

    public GetBranchesQueryHandler(IBranchRepository branchRepository)
    {
        _branchRepository = branchRepository;
    }

    public async Task<PagedResult<BranchDto>> Handle(
        GetBranchesQuery request,
        CancellationToken cancellationToken)
    {
        var filter = new OrganizationFilter(
            request.PageNumber,
            request.PageSize,
            request.Search,
            request.IncludeInactive);

        var pagedBranches = await _branchRepository.GetPagedAsync(filter, cancellationToken);
        return pagedBranches.ToDtoResult();
    }
}
