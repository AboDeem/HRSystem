using SMIT.HR.Application.Common.Models;
using SMIT.HR.Application.Leave.Common;
using SMIT.HR.Domain.Leave;

namespace SMIT.HR.Application.Abstractions.Persistence;

public interface IHolidayRepository
{
    Task AddAsync(Holiday holiday, CancellationToken cancellationToken);
    Task<bool> ExistsByCodeAsync(string code, Guid? excludeHolidayId, CancellationToken cancellationToken);
    Task<Holiday?> GetByIdReadOnlyAsync(Guid holidayId, CancellationToken cancellationToken);
    Task<PagedResult<Holiday>> GetPagedAsync(HolidayFilter filter, CancellationToken cancellationToken);
}
