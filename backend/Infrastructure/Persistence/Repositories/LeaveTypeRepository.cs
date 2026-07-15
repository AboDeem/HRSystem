using Microsoft.EntityFrameworkCore;
using SMIT.HR.Application.Abstractions.Persistence;
using SMIT.HR.Application.Common.Models;
using SMIT.HR.Application.Leave.Common;
using SMIT.HR.Domain.Leave;

namespace SMIT.HR.Infrastructure.Persistence.Repositories;

public sealed class LeaveTypeRepository : ILeaveTypeRepository
{
    private readonly HrDbContext _dbContext;

    public LeaveTypeRepository(HrDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task AddAsync(LeaveType leaveType, CancellationToken cancellationToken)
    {
        return _dbContext.LeaveTypes.AddAsync(leaveType, cancellationToken).AsTask();
    }

    public Task<bool> ExistsByCodeAsync(string code, Guid? excludeLeaveTypeId, CancellationToken cancellationToken)
    {
        var normalizedCode = NormalizeCode(code);

        return _dbContext.LeaveTypes.AnyAsync(
            leaveType => leaveType.Code == normalizedCode
                         && (!excludeLeaveTypeId.HasValue || leaveType.Id != excludeLeaveTypeId.Value),
            cancellationToken);
    }

    public Task<LeaveType?> GetByIdReadOnlyAsync(Guid leaveTypeId, CancellationToken cancellationToken)
    {
        return _dbContext.LeaveTypes
            .AsNoTracking()
            .SingleOrDefaultAsync(leaveType => leaveType.Id == leaveTypeId, cancellationToken);
    }

    public async Task<PagedResult<LeaveType>> GetPagedAsync(LeaveTypeFilter filter, CancellationToken cancellationToken)
    {
        var query = _dbContext.LeaveTypes.AsNoTracking().AsQueryable();

        if (!filter.IncludeInactive)
        {
            query = query.Where(leaveType => leaveType.IsActive);
        }

        if (filter.Category.HasValue)
        {
            query = query.Where(leaveType => leaveType.Category == filter.Category.Value);
        }

        if (!string.IsNullOrWhiteSpace(filter.Search))
        {
            var searchTerm = filter.Search.Trim();
            query = query.Where(leaveType =>
                leaveType.Code.Contains(searchTerm)
                || leaveType.NameEnglish.Contains(searchTerm)
                || leaveType.NameArabic.Contains(searchTerm));
        }

        var totalCount = await query.CountAsync(cancellationToken);

        var leaveTypes = await query
            .OrderBy(leaveType => leaveType.Code)
            .Skip((filter.PageNumber - 1) * filter.PageSize)
            .Take(filter.PageSize)
            .ToListAsync(cancellationToken);

        return new PagedResult<LeaveType>(leaveTypes, totalCount, filter.PageNumber, filter.PageSize);
    }

    private static string NormalizeCode(string value)
    {
        return value.Trim().ToUpperInvariant();
    }
}
