using FluentValidation;
using SMIT.HR.Application.Abstractions.Messaging;
using SMIT.HR.Application.Abstractions.Persistence;
using SMIT.HR.Application.Common.Exceptions;
using SMIT.HR.Application.Leave.Common;
using SMIT.HR.Application.Leave.Dtos;
using SMIT.HR.Domain.Leave;

namespace SMIT.HR.Application.Leave.Holidays.Commands.CreateHoliday;

public sealed record CreateHolidayCommand(
    string Code,
    string NameEnglish,
    string NameArabic,
    DateOnly Date,
    string? Description) : ICommand<HolidayDto>;

public sealed class CreateHolidayCommandValidator : AbstractValidator<CreateHolidayCommand>
{
    public CreateHolidayCommandValidator()
    {
        RuleFor(x => x.Code).NotEmpty().MaximumLength(30);
        RuleFor(x => x.NameEnglish).NotEmpty().MaximumLength(150);
        RuleFor(x => x.NameArabic).NotEmpty().MaximumLength(150);
        RuleFor(x => x.Description).MaximumLength(500).When(x => !string.IsNullOrWhiteSpace(x.Description));
    }
}

public sealed class CreateHolidayCommandHandler : ICommandHandler<CreateHolidayCommand, HolidayDto>
{
    private readonly IHolidayRepository _holidayRepository;
    private readonly IUnitOfWork _unitOfWork;

    public CreateHolidayCommandHandler(IHolidayRepository holidayRepository, IUnitOfWork unitOfWork)
    {
        _holidayRepository = holidayRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<HolidayDto> Handle(CreateHolidayCommand request, CancellationToken cancellationToken)
    {
        if (await _holidayRepository.ExistsByCodeAsync(request.Code, null, cancellationToken))
        {
            throw new ConflictException($"Holiday code '{request.Code}' already exists.");
        }

        var holiday = Holiday.Create(
            request.Code,
            request.NameEnglish,
            request.NameArabic,
            request.Date,
            request.Description);

        await _holidayRepository.AddAsync(holiday, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return holiday.ToDto();
    }
}
