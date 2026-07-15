using FluentValidation;
using SMIT.HR.Application.Abstractions.Messaging;
using SMIT.HR.Application.Abstractions.Persistence;
using SMIT.HR.Application.Common.Models;
using SMIT.HR.Application.Organization.Common;
using SMIT.HR.Application.Organization.Dtos;

namespace SMIT.HR.Application.Organization.JobTitles.Queries.GetJobTitles;

public sealed record GetJobTitlesQuery(
    int PageNumber = 1,
    int PageSize = 20,
    string? Search = null,
    bool IncludeInactive = false) : IQuery<PagedResult<JobTitleDto>>;

public sealed class GetJobTitlesQueryValidator : AbstractValidator<GetJobTitlesQuery>
{
    public GetJobTitlesQueryValidator()
    {
        RuleFor(x => x.PageNumber).GreaterThan(0);
        RuleFor(x => x.PageSize).InclusiveBetween(1, 100);
        RuleFor(x => x.Search).MaximumLength(100).When(x => !string.IsNullOrWhiteSpace(x.Search));
    }
}

public sealed class GetJobTitlesQueryHandler : IQueryHandler<GetJobTitlesQuery, PagedResult<JobTitleDto>>
{
    private readonly IJobTitleRepository _jobTitleRepository;

    public GetJobTitlesQueryHandler(IJobTitleRepository jobTitleRepository)
    {
        _jobTitleRepository = jobTitleRepository;
    }

    public async Task<PagedResult<JobTitleDto>> Handle(
        GetJobTitlesQuery request,
        CancellationToken cancellationToken)
    {
        var filter = new OrganizationFilter(
            request.PageNumber,
            request.PageSize,
            request.Search,
            request.IncludeInactive);

        var pagedJobTitles = await _jobTitleRepository.GetPagedAsync(filter, cancellationToken);
        return pagedJobTitles.ToDtoResult();
    }
}
