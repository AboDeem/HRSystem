using Microsoft.EntityFrameworkCore;
using SMIT.HR.Application.Abstractions.Persistence;
using SMIT.HR.Application.Common.Models;
using SMIT.HR.Application.Organization.Common;
using SMIT.HR.Domain.Organization;

namespace SMIT.HR.Infrastructure.Persistence.Repositories;

public sealed class BranchRepository : IBranchRepository
{
    private readonly HrDbContext _dbContext;

    public BranchRepository(HrDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task AddAsync(Branch branch, CancellationToken cancellationToken)
    {
        return _dbContext.Branches.AddAsync(branch, cancellationToken).AsTask();
    }

    public Task<bool> ExistsByCodeAsync(string code, Guid? excludeBranchId, CancellationToken cancellationToken)
    {
        var normalizedCode = NormalizeCode(code);

        return _dbContext.Branches.AnyAsync(
            branch => branch.Code == normalizedCode
                      && (!excludeBranchId.HasValue || branch.Id != excludeBranchId.Value),
            cancellationToken);
    }

    public Task<Branch?> GetByIdAsync(Guid branchId, CancellationToken cancellationToken)
    {
        return _dbContext.Branches.SingleOrDefaultAsync(branch => branch.Id == branchId, cancellationToken);
    }

    public Task<Branch?> GetByIdReadOnlyAsync(Guid branchId, CancellationToken cancellationToken)
    {
        return _dbContext.Branches
            .AsNoTracking()
            .SingleOrDefaultAsync(branch => branch.Id == branchId, cancellationToken);
    }

    public async Task<PagedResult<Branch>> GetPagedAsync(OrganizationFilter filter, CancellationToken cancellationToken)
    {
        var query = _dbContext.Branches.AsNoTracking().AsQueryable();

        if (!filter.IncludeInactive)
        {
            query = query.Where(branch => branch.IsActive);
        }

        if (!string.IsNullOrWhiteSpace(filter.Search))
        {
            var searchTerm = filter.Search.Trim();
            query = query.Where(branch =>
                branch.Code.Contains(searchTerm)
                || branch.NameEnglish.Contains(searchTerm)
                || branch.NameArabic.Contains(searchTerm)
                || branch.City.Contains(searchTerm));
        }

        var totalCount = await query.CountAsync(cancellationToken);

        var branches = await query
            .OrderBy(branch => branch.Code)
            .Skip((filter.PageNumber - 1) * filter.PageSize)
            .Take(filter.PageSize)
            .ToListAsync(cancellationToken);

        return new PagedResult<Branch>(branches, totalCount, filter.PageNumber, filter.PageSize);
    }

    private static string NormalizeCode(string value)
    {
        return value.Trim().ToUpperInvariant();
    }
}
