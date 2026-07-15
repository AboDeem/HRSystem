using FluentValidation;
using SMIT.HR.Application.Abstractions.Messaging;
using SMIT.HR.Application.Abstractions.Persistence;
using SMIT.HR.Application.Common.Exceptions;

namespace SMIT.HR.Application.Payroll.PayrollGroups.Commands.DeactivatePayrollGroup;

public sealed record DeactivatePayrollGroupCommand(Guid GroupId) : ICommand<bool>;

public sealed class DeactivatePayrollGroupCommandValidator : AbstractValidator<DeactivatePayrollGroupCommand>
{
    public DeactivatePayrollGroupCommandValidator()
    {
        RuleFor(x => x.GroupId).NotEmpty();
    }
}

public sealed class DeactivatePayrollGroupCommandHandler : ICommandHandler<DeactivatePayrollGroupCommand, bool>
{
    private readonly IPayrollGroupRepository _groupRepository;
    private readonly IEmployeeSalaryPackageRepository _packageRepository;
    private readonly IUnitOfWork _unitOfWork;

    public DeactivatePayrollGroupCommandHandler(
        IPayrollGroupRepository groupRepository,
        IEmployeeSalaryPackageRepository packageRepository,
        IUnitOfWork unitOfWork)
    {
        _groupRepository = groupRepository;
        _packageRepository = packageRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<bool> Handle(DeactivatePayrollGroupCommand request, CancellationToken cancellationToken)
    {
        var group = await _groupRepository.GetByIdAsync(request.GroupId, cancellationToken);
        if (group is null)
        {
            throw new NotFoundException($"Payroll group '{request.GroupId}' was not found.");
        }

        if (await _packageRepository.HasActivePackagesUsingPayrollGroupAsync(request.GroupId, cancellationToken))
        {
            throw new ConflictException(
                "Cannot deactivate payroll group while active employee salary packages still reference it.");
        }

        group.Deactivate();
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return true;
    }
}
