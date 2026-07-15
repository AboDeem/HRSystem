using FluentValidation;
using SMIT.HR.Application.Abstractions.Messaging;
using SMIT.HR.Application.Abstractions.Persistence;
using SMIT.HR.Application.Common.Exceptions;
using SMIT.HR.Application.Payroll.Common;
using SMIT.HR.Application.Payroll.Dtos;
using SMIT.HR.Domain.Payroll;

namespace SMIT.HR.Application.Payroll.PayrollGroups.Commands.CreatePayrollGroup;

public sealed record CreatePayrollGroupCommand(
    string Code,
    string NameEnglish,
    string NameArabic,
    string? Description) : ICommand<PayrollGroupDto>;

public sealed class CreatePayrollGroupCommandValidator : AbstractValidator<CreatePayrollGroupCommand>
{
    public CreatePayrollGroupCommandValidator()
    {
        RuleFor(x => x.Code).NotEmpty().MaximumLength(30);
        RuleFor(x => x.NameEnglish).NotEmpty().MaximumLength(150);
        RuleFor(x => x.NameArabic).NotEmpty().MaximumLength(150);
        RuleFor(x => x.Description).MaximumLength(500).When(x => !string.IsNullOrWhiteSpace(x.Description));
    }
}

public sealed class CreatePayrollGroupCommandHandler : ICommandHandler<CreatePayrollGroupCommand, PayrollGroupDto>
{
    private readonly IPayrollGroupRepository _groupRepository;
    private readonly IUnitOfWork _unitOfWork;

    public CreatePayrollGroupCommandHandler(IPayrollGroupRepository groupRepository, IUnitOfWork unitOfWork)
    {
        _groupRepository = groupRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<PayrollGroupDto> Handle(CreatePayrollGroupCommand request, CancellationToken cancellationToken)
    {
        if (await _groupRepository.ExistsByCodeAsync(request.Code, null, cancellationToken))
        {
            throw new ConflictException($"Payroll group code '{request.Code}' already exists.");
        }

        var group = PayrollGroup.Create(
            request.Code,
            request.NameEnglish,
            request.NameArabic,
            request.Description);

        await _groupRepository.AddAsync(group, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return group.ToDto();
    }
}
