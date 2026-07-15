using FluentValidation;
using SMIT.HR.Application.Abstractions.Messaging;
using SMIT.HR.Application.Abstractions.Persistence;
using SMIT.HR.Application.Common.Exceptions;
using SMIT.HR.Application.Leave.Common;
using SMIT.HR.Application.Leave.Dtos;
using SMIT.HR.Domain.Leave;
using SMIT.HR.Domain.Leave.Enums;

namespace SMIT.HR.Application.Leave.LeaveTypes.Commands.CreateLeaveType;

public sealed record CreateLeaveTypeCommand(
    string Code,
    string NameEnglish,
    string NameArabic,
    LeaveCategory Category,
    bool IsPaid,
    bool RequiresBalance,
    bool AllowNegativeBalance,
    decimal MaxNegativeBalanceDays,
    string? Description) : ICommand<LeaveTypeDto>;

public sealed class CreateLeaveTypeCommandValidator : AbstractValidator<CreateLeaveTypeCommand>
{
    public CreateLeaveTypeCommandValidator()
    {
        RuleFor(x => x.Code).NotEmpty().MaximumLength(30);
        RuleFor(x => x.NameEnglish).NotEmpty().MaximumLength(150);
        RuleFor(x => x.NameArabic).NotEmpty().MaximumLength(150);
        RuleFor(x => x.Category).IsInEnum();
        RuleFor(x => x.MaxNegativeBalanceDays).GreaterThanOrEqualTo(0);
        RuleFor(x => x.Description).MaximumLength(500).When(x => !string.IsNullOrWhiteSpace(x.Description));
    }
}

public sealed class CreateLeaveTypeCommandHandler : ICommandHandler<CreateLeaveTypeCommand, LeaveTypeDto>
{
    private readonly ILeaveTypeRepository _leaveTypeRepository;
    private readonly IUnitOfWork _unitOfWork;

    public CreateLeaveTypeCommandHandler(ILeaveTypeRepository leaveTypeRepository, IUnitOfWork unitOfWork)
    {
        _leaveTypeRepository = leaveTypeRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<LeaveTypeDto> Handle(CreateLeaveTypeCommand request, CancellationToken cancellationToken)
    {
        if (await _leaveTypeRepository.ExistsByCodeAsync(request.Code, null, cancellationToken))
        {
            throw new ConflictException($"Leave type code '{request.Code}' already exists.");
        }

        var leaveType = LeaveType.Create(
            request.Code,
            request.NameEnglish,
            request.NameArabic,
            request.Category,
            request.IsPaid,
            request.RequiresBalance,
            request.AllowNegativeBalance,
            request.MaxNegativeBalanceDays,
            request.Description);

        await _leaveTypeRepository.AddAsync(leaveType, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return leaveType.ToDto();
    }
}
