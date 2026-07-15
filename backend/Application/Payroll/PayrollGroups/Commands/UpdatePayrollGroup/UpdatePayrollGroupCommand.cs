using FluentValidation;
using SMIT.HR.Application.Abstractions.Messaging;
using SMIT.HR.Application.Abstractions.Persistence;
using SMIT.HR.Application.Common.Exceptions;
using SMIT.HR.Application.Payroll.Common;
using SMIT.HR.Application.Payroll.Dtos;

namespace SMIT.HR.Application.Payroll.PayrollGroups.Commands.UpdatePayrollGroup;

public sealed record UpdatePayrollGroupCommand(
    Guid GroupId,
    string Code,
    string NameEnglish,
    string NameArabic,
    string? Description,
    bool IsActive) : ICommand<PayrollGroupDto>;

public sealed class UpdatePayrollGroupCommandValidator : AbstractValidator<UpdatePayrollGroupCommand>
{
    public UpdatePayrollGroupCommandValidator()
    {
        RuleFor(x => x.GroupId).NotEmpty();
        RuleFor(x => x.Code).NotEmpty().MaximumLength(30);
        RuleFor(x => x.NameEnglish).NotEmpty().MaximumLength(150);
        RuleFor(x => x.NameArabic).NotEmpty().MaximumLength(150);
        RuleFor(x => x.Description).MaximumLength(500).When(x => !string.IsNullOrWhiteSpace(x.Description));
    }
}

public sealed class UpdatePayrollGroupCommandHandler : ICommandHandler<UpdatePayrollGroupCommand, PayrollGroupDto>
{
    private readonly IPayrollGroupRepository _groupRepository;
    private readonly IEmployeeSalaryPackageRepository _packageRepository;
    private readonly IUnitOfWork _unitOfWork;

    public UpdatePayrollGroupCommandHandler(
        IPayrollGroupRepository groupRepository,
        IEmployeeSalaryPackageRepository packageRepository,
        IUnitOfWork unitOfWork)
    {
        _groupRepository = groupRepository;
        _packageRepository = packageRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<PayrollGroupDto> Handle(UpdatePayrollGroupCommand request, CancellationToken cancellationToken)
    {
        var group = await _groupRepository.GetByIdAsync(request.GroupId, cancellationToken);
        if (group is null)
        {
            throw new NotFoundException($"Payroll group '{request.GroupId}' was not found.");
        }

        if (await _groupRepository.ExistsByCodeAsync(request.Code, request.GroupId, cancellationToken))
        {
            throw new ConflictException($"Payroll group code '{request.Code}' already exists.");
        }

        group.UpdateDetails(request.Code, request.NameEnglish, request.NameArabic, request.Description);

        if (!request.IsActive
            && await _packageRepository.HasActivePackagesUsingPayrollGroupAsync(request.GroupId, cancellationToken))
        {
            throw new ConflictException(
                "Cannot deactivate payroll group while active employee salary packages still reference it.");
        }

        if (request.IsActive)
        {
            group.Activate();
        }
        else
        {
            group.Deactivate();
        }

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return group.ToDto();
    }
}
