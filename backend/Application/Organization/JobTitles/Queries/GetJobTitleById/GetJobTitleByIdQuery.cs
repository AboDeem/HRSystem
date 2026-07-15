using FluentValidation;
using SMIT.HR.Application.Abstractions.Messaging;
using SMIT.HR.Application.Abstractions.Persistence;
using SMIT.HR.Application.Common.Exceptions;
using SMIT.HR.Application.Organization.Common;
using SMIT.HR.Application.Organization.Dtos;

namespace SMIT.HR.Application.Organization.JobTitles.Queries.GetJobTitleById;

public sealed record GetJobTitleByIdQuery(Guid JobTitleId) : IQuery<JobTitleDto>;

public sealed class GetJobTitleByIdQueryValidator : AbstractValidator<GetJobTitleByIdQuery>
{
    public GetJobTitleByIdQueryValidator()
    {
        RuleFor(x => x.JobTitleId).NotEmpty();
    }
}

public sealed class GetJobTitleByIdQueryHandler : IQueryHandler<GetJobTitleByIdQuery, JobTitleDto>
{
    private readonly IJobTitleRepository _jobTitleRepository;

    public GetJobTitleByIdQueryHandler(IJobTitleRepository jobTitleRepository)
    {
        _jobTitleRepository = jobTitleRepository;
    }

    public async Task<JobTitleDto> Handle(GetJobTitleByIdQuery request, CancellationToken cancellationToken)
    {
        var jobTitle = await _jobTitleRepository.GetByIdReadOnlyAsync(request.JobTitleId, cancellationToken);
        if (jobTitle is null)
        {
            throw new NotFoundException($"Job title '{request.JobTitleId}' was not found.");
        }

        return jobTitle.ToDto();
    }
}
