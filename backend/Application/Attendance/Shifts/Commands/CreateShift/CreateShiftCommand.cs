using FluentValidation;
using SMIT.HR.Application.Abstractions.Messaging;
using SMIT.HR.Application.Abstractions.Persistence;
using SMIT.HR.Application.Attendance.Common;
using SMIT.HR.Application.Attendance.Dtos;
using SMIT.HR.Application.Common.Exceptions;
using SMIT.HR.Domain.Attendance;

namespace SMIT.HR.Application.Attendance.Shifts.Commands.CreateShift;

public sealed record CreateShiftCommand(
    string Code,
    string NameEnglish,
    string NameArabic,
    TimeOnly StartTime,
    TimeOnly EndTime,
    int BreakMinutes,
    int GracePeriodMinutes,
    bool IsFlexible,
    string? Description) : ICommand<ShiftDto>;

public sealed class CreateShiftCommandValidator : AbstractValidator<CreateShiftCommand>
{
    public CreateShiftCommandValidator()
    {
        RuleFor(x => x.Code).NotEmpty().MaximumLength(30);
        RuleFor(x => x.NameEnglish).NotEmpty().MaximumLength(150);
        RuleFor(x => x.NameArabic).NotEmpty().MaximumLength(150);
        RuleFor(x => x.EndTime).GreaterThan(x => x.StartTime);
        RuleFor(x => x.BreakMinutes).GreaterThanOrEqualTo(0);
        RuleFor(x => x.GracePeriodMinutes).GreaterThanOrEqualTo(0);
        RuleFor(x => x.Description).MaximumLength(500).When(x => !string.IsNullOrWhiteSpace(x.Description));
        RuleFor(x => x)
            .Must(x => x.BreakMinutes < (int)(x.EndTime - x.StartTime).TotalMinutes)
            .WithMessage("Break minutes must be less than total shift duration.");
    }
}

public sealed class CreateShiftCommandHandler : ICommandHandler<CreateShiftCommand, ShiftDto>
{
    private readonly IShiftRepository _shiftRepository;
    private readonly IUnitOfWork _unitOfWork;

    public CreateShiftCommandHandler(IShiftRepository shiftRepository, IUnitOfWork unitOfWork)
    {
        _shiftRepository = shiftRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<ShiftDto> Handle(CreateShiftCommand request, CancellationToken cancellationToken)
    {
        if (await _shiftRepository.ExistsByCodeAsync(request.Code, null, cancellationToken))
        {
            throw new ConflictException($"Shift code '{request.Code}' already exists.");
        }

        var shift = Shift.Create(
            request.Code,
            request.NameEnglish,
            request.NameArabic,
            request.StartTime,
            request.EndTime,
            request.BreakMinutes,
            request.GracePeriodMinutes,
            request.IsFlexible,
            request.Description);

        await _shiftRepository.AddAsync(shift, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return shift.ToDto();
    }
}
