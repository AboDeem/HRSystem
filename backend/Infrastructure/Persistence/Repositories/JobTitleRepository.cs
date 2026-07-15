using Microsoft.EntityFrameworkCore;
using SMIT.HR.Application.Abstractions.Persistence;
using SMIT.HR.Application.Common.Models;
using SMIT.HR.Application.Organization.Common;
using SMIT.HR.Domain.Organization;

namespace SMIT.HR.Infrastructure.Persistence.Repositories;

public sealed class JobTitleRepository : IJobTitleRepository
{
    private readonly HrDbContext _dbContext;

    public JobTitleRepository(HrDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task AddAsync(JobTitle jobTitle, CancellationToken cancellationToken)
    {
        return _dbContext.JobTitles.AddAsync(jobTitle, cancellationToken).AsTask();
    }

    public Task<bool> ExistsByCodeAsync(string code, Guid? excludeJobTitleId, CancellationToken cancellationToken)
    {
        var normalizedCode = NormalizeCode(code);

        return _dbContext.JobTitles.AnyAsync(
            jobTitle => jobTitle.Code == normalizedCode
                        && (!excludeJobTitleId.HasValue || jobTitle.Id != excludeJobTitleId.Value),
            cancellationToken);
    }

    public Task<JobTitle?> GetByIdAsync(Guid jobTitleId, CancellationToken cancellationToken)
    {
        return _dbContext.JobTitles.SingleOrDefaultAsync(jobTitle => jobTitle.Id == jobTitleId, cancellationToken);
    }

    public Task<JobTitle?> GetByIdReadOnlyAsync(Guid jobTitleId, CancellationToken cancellationToken)
    {
        return _dbContext.JobTitles
            .AsNoTracking()
            .SingleOrDefaultAsync(jobTitle => jobTitle.Id == jobTitleId, cancellationToken);
    }

    public async Task<PagedResult<JobTitle>> GetPagedAsync(
        OrganizationFilter filter,
        CancellationToken cancellationToken)
    {
        var query = _dbContext.JobTitles.AsNoTracking().AsQueryable();

        if (!filter.IncludeInactive)
        {
            query = query.Where(jobTitle => jobTitle.IsActive);
        }

        if (!string.IsNullOrWhiteSpace(filter.Search))
        {
            var searchTerm = filter.Search.Trim();
            query = query.Where(jobTitle =>
                jobTitle.Code.Contains(searchTerm)
                || jobTitle.NameEnglish.Contains(searchTerm)
                || jobTitle.NameArabic.Contains(searchTerm));
        }

        var totalCount = await query.CountAsync(cancellationToken);

        var jobTitles = await query
            .OrderBy(jobTitle => jobTitle.Code)
            .Skip((filter.PageNumber - 1) * filter.PageSize)
            .Take(filter.PageSize)
            .ToListAsync(cancellationToken);

        return new PagedResult<JobTitle>(jobTitles, totalCount, filter.PageNumber, filter.PageSize);
    }

    private static string NormalizeCode(string value)
    {
        return value.Trim().ToUpperInvariant();
    }
}
