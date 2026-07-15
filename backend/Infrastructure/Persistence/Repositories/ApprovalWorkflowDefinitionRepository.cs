using Microsoft.EntityFrameworkCore;
using SMIT.HR.Application.Abstractions.Persistence;
using SMIT.HR.Application.Approvals.Common;
using SMIT.HR.Application.Common.Models;
using SMIT.HR.Domain.Approvals;

namespace SMIT.HR.Infrastructure.Persistence.Repositories;

public sealed class ApprovalWorkflowDefinitionRepository : IApprovalWorkflowDefinitionRepository
{
    private readonly HrDbContext _dbContext;

    public ApprovalWorkflowDefinitionRepository(HrDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task AddAsync(ApprovalWorkflowDefinition definition, CancellationToken cancellationToken)
    {
        return _dbContext.ApprovalWorkflowDefinitions.AddAsync(definition, cancellationToken).AsTask();
    }

    public Task<bool> ExistsByCodeAsync(
        string code,
        Guid? excludeDefinitionId,
        CancellationToken cancellationToken)
    {
        var normalizedCode = NormalizeCode(code);

        return _dbContext.ApprovalWorkflowDefinitions.AnyAsync(
            definition => definition.Code == normalizedCode
                          && (!excludeDefinitionId.HasValue || definition.Id != excludeDefinitionId.Value),
            cancellationToken);
    }

    public Task<ApprovalWorkflowDefinition?> GetByIdAsync(
        Guid definitionId,
        CancellationToken cancellationToken)
    {
        return _dbContext.ApprovalWorkflowDefinitions
            .Include(definition => definition.Steps)
            .SingleOrDefaultAsync(definition => definition.Id == definitionId, cancellationToken);
    }

    public Task<ApprovalWorkflowDefinition?> GetByIdReadOnlyAsync(
        Guid definitionId,
        CancellationToken cancellationToken)
    {
        return _dbContext.ApprovalWorkflowDefinitions
            .AsNoTracking()
            .Include(definition => definition.Steps)
            .SingleOrDefaultAsync(definition => definition.Id == definitionId, cancellationToken);
    }

    public async Task<PagedResult<ApprovalWorkflowDefinition>> GetPagedAsync(
        ApprovalWorkflowDefinitionFilter filter,
        CancellationToken cancellationToken)
    {
        var query = _dbContext.ApprovalWorkflowDefinitions
            .AsNoTracking()
            .Include(definition => definition.Steps)
            .AsQueryable();

        if (!filter.IncludeInactive)
        {
            query = query.Where(definition => definition.IsActive);
        }

        if (!string.IsNullOrWhiteSpace(filter.Search))
        {
            var searchTerm = filter.Search.Trim();
            query = query.Where(definition =>
                definition.Code.Contains(searchTerm)
                || definition.NameEnglish.Contains(searchTerm)
                || definition.NameArabic.Contains(searchTerm));
        }

        var totalCount = await query.CountAsync(cancellationToken);

        var definitions = await query
            .OrderBy(definition => definition.Code)
            .Skip((filter.PageNumber - 1) * filter.PageSize)
            .Take(filter.PageSize)
            .ToListAsync(cancellationToken);

        return new PagedResult<ApprovalWorkflowDefinition>(
            definitions,
            totalCount,
            filter.PageNumber,
            filter.PageSize);
    }

    private static string NormalizeCode(string value)
    {
        return value.Trim().ToUpperInvariant();
    }
}
