using Microsoft.EntityFrameworkCore;
using SMIT.HR.Application.Abstractions.Persistence;
using SMIT.HR.Application.Attendance.Common;
using SMIT.HR.Application.Common.Models;
using SMIT.HR.Domain.Attendance;

namespace SMIT.HR.Infrastructure.Persistence.Repositories;

public sealed class ShiftRepository : IShiftRepository
{
    private readonly HrDbContext _dbContext;

    public ShiftRepository(HrDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task AddAsync(Shift shift, CancellationToken cancellationToken)
    {
        return _dbContext.Shifts.AddAsync(shift, cancellationToken).AsTask();
    }

    public Task<bool> ExistsByCodeAsync(string code, Guid? excludeShiftId, CancellationToken cancellationToken)
    {
        var normalizedCode = NormalizeCode(code);

        return _dbContext.Shifts.AnyAsync(
            shift => shift.Code == normalizedCode
                     && (!excludeShiftId.HasValue || shift.Id != excludeShiftId.Value),
            cancellationToken);
    }

    public Task<Shift?> GetByIdReadOnlyAsync(Guid shiftId, CancellationToken cancellationToken)
    {
        return _dbContext.Shifts
            .AsNoTracking()
            .SingleOrDefaultAsync(shift => shift.Id == shiftId, cancellationToken);
    }

    public async Task<PagedResult<Shift>> GetPagedAsync(ShiftFilter filter, CancellationToken cancellationToken)
    {
        var query = _dbContext.Shifts.AsNoTracking().AsQueryable();

        if (!filter.IncludeInactive)
        {
            query = query.Where(shift => shift.IsActive);
        }

        if (!string.IsNullOrWhiteSpace(filter.Search))
        {
            var searchTerm = filter.Search.Trim();
            query = query.Where(shift =>
                shift.Code.Contains(searchTerm)
                || shift.NameEnglish.Contains(searchTerm)
                || shift.NameArabic.Contains(searchTerm));
        }

        var totalCount = await query.CountAsync(cancellationToken);

        var shifts = await query
            .OrderBy(shift => shift.Code)
            .Skip((filter.PageNumber - 1) * filter.PageSize)
            .Take(filter.PageSize)
            .ToListAsync(cancellationToken);

        return new PagedResult<Shift>(shifts, totalCount, filter.PageNumber, filter.PageSize);
    }

    private static string NormalizeCode(string value)
    {
        return value.Trim().ToUpperInvariant();
    }
}
