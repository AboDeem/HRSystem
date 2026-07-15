using FluentValidation;
using SMIT.HR.Application.Abstractions.Messaging;
using SMIT.HR.Application.Abstractions.Persistence;
using SMIT.HR.Application.Common.Exceptions;
using SMIT.HR.Application.Leave.Common;
using SMIT.HR.Application.Leave.Dtos;

namespace SMIT.HR.Application.Leave.Holidays.Queries.GetHolidayById;

public sealed record GetHolidayByIdQuery(Guid Id) : IQuery<HolidayDto>;

public sealed class GetHolidayByIdQueryValidator : AbstractValidator<GetHolidayByIdQuery>
{
    public GetHolidayByIdQueryValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
    }
}

public sealed class GetHolidayByIdQueryHandler : IQueryHandler<GetHolidayByIdQuery, HolidayDto>
{
    private readonly IHolidayRepository _holidayRepository;

    public GetHolidayByIdQueryHandler(IHolidayRepository holidayRepository)
    {
        _holidayRepository = holidayRepository;
    }

    public async Task<HolidayDto> Handle(GetHolidayByIdQuery request, CancellationToken cancellationToken)
    {
        var holiday = await _holidayRepository.GetByIdReadOnlyAsync(request.Id, cancellationToken);
        if (holiday is null)
        {
            throw new NotFoundException($"Holiday '{request.Id}' was not found.");
        }

        return holiday.ToDto();
    }
}
