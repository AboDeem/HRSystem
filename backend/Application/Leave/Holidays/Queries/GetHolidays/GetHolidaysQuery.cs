using FluentValidation;
using SMIT.HR.Application.Abstractions.Messaging;
using SMIT.HR.Application.Abstractions.Persistence;
using SMIT.HR.Application.Common.Models;
using SMIT.HR.Application.Leave.Common;
using SMIT.HR.Application.Leave.Dtos;

namespace SMIT.HR.Application.Leave.Holidays.Queries.GetHolidays;

public sealed record GetHolidaysQuery(
    int PageNumber = 1,
    int PageSize = 20,
    string? Search = null,
    int? Year = null,
    bool IncludeInactive = false) : IQuery<PagedResult<HolidayDto>>;

public sealed class GetHolidaysQueryValidator : AbstractValidator<GetHolidaysQuery>
{
    public GetHolidaysQueryValidator()
    {
        RuleFor(x => x.PageNumber).GreaterThan(0);
        RuleFor(x => x.PageSize).InclusiveBetween(1, 100);
        RuleFor(x => x.Search).MaximumLength(100).When(x => !string.IsNullOrWhiteSpace(x.Search));
        RuleFor(x => x.Year).InclusiveBetween(2000, 2100).When(x => x.Year.HasValue);
    }
}

public sealed class GetHolidaysQueryHandler : IQueryHandler<GetHolidaysQuery, PagedResult<HolidayDto>>
{
    private readonly IHolidayRepository _holidayRepository;

    public GetHolidaysQueryHandler(IHolidayRepository holidayRepository)
    {
        _holidayRepository = holidayRepository;
    }

    public async Task<PagedResult<HolidayDto>> Handle(GetHolidaysQuery request, CancellationToken cancellationToken)
    {
        var result = await _holidayRepository.GetPagedAsync(
            new HolidayFilter(request.PageNumber, request.PageSize, request.Search, request.Year, request.IncludeInactive),
            cancellationToken);

        return result.ToDtoResult();
    }
}
