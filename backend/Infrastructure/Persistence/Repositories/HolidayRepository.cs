using Microsoft.EntityFrameworkCore;
using SMIT.HR.Application.Abstractions.Persistence;
using SMIT.HR.Application.Common.Models;
using SMIT.HR.Application.Leave.Common;
using SMIT.HR.Domain.Leave;

namespace SMIT.HR.Infrastructure.Persistence.Repositories;

public sealed class HolidayRepository : IHolidayRepository
{
    private readonly HrDbContext _dbContext;

    public HolidayRepository(HrDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task AddAsync(Holiday holiday, CancellationToken cancellationToken)
    {
        return _dbContext.Holidays.AddAsync(holiday, cancellationToken).AsTask();
    }

    public Task<bool> ExistsByCodeAsync(string code, Guid? excludeHolidayId, CancellationToken cancellationToken)
    {
        var normalizedCode = NormalizeCode(code);

        return _dbContext.Holidays.AnyAsync(
            holiday => holiday.Code == normalizedCode
                       && (!excludeHolidayId.HasValue || holiday.Id != excludeHolidayId.Value),
            cancellationToken);
    }

    public Task<Holiday?> GetByIdReadOnlyAsync(Guid holidayId, CancellationToken cancellationToken)
    {
        return _dbContext.Holidays
            .AsNoTracking()
            .SingleOrDefaultAsync(holiday => holiday.Id == holidayId, cancellationToken);
    }

    public async Task<PagedResult<Holiday>> GetPagedAsync(HolidayFilter filter, CancellationToken cancellationToken)
    {
        var query = _dbContext.Holidays.AsNoTracking().AsQueryable();

        if (!filter.IncludeInactive)
        {
            query = query.Where(holiday => holiday.IsActive);
        }

        if (filter.Year.HasValue)
        {
            query = query.Where(holiday => holiday.Date.Year == filter.Year.Value);
        }

        if (!string.IsNullOrWhiteSpace(filter.Search))
        {
            var searchTerm = filter.Search.Trim();
            query = query.Where(holiday =>
                holiday.Code.Contains(searchTerm)
                || holiday.NameEnglish.Contains(searchTerm)
                || holiday.NameArabic.Contains(searchTerm));
        }

        var totalCount = await query.CountAsync(cancellationToken);

        var holidays = await query
            .OrderBy(holiday => holiday.Date)
            .ThenBy(holiday => holiday.Code)
            .Skip((filter.PageNumber - 1) * filter.PageSize)
            .Take(filter.PageSize)
            .ToListAsync(cancellationToken);

        return new PagedResult<Holiday>(holidays, totalCount, filter.PageNumber, filter.PageSize);
    }

    private static string NormalizeCode(string value)
    {
        return value.Trim().ToUpperInvariant();
    }
}
