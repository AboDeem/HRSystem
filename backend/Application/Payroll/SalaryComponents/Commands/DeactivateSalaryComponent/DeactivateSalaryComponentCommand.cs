using FluentValidation;
using SMIT.HR.Application.Abstractions.Messaging;
using SMIT.HR.Application.Abstractions.Persistence;
using SMIT.HR.Application.Common.Exceptions;

namespace SMIT.HR.Application.Payroll.SalaryComponents.Commands.DeactivateSalaryComponent;

public sealed record DeactivateSalaryComponentCommand(Guid ComponentId) : ICommand<bool>;

public sealed class DeactivateSalaryComponentCommandValidator : AbstractValidator<DeactivateSalaryComponentCommand>
{
    public DeactivateSalaryComponentCommandValidator()
    {
        RuleFor(x => x.ComponentId).NotEmpty();
    }
}

public sealed class DeactivateSalaryComponentCommandHandler
    : ICommandHandler<DeactivateSalaryComponentCommand, bool>
{
    private readonly ISalaryComponentRepository _componentRepository;
    private readonly IEmployeeSalaryPackageRepository _packageRepository;
    private readonly IUnitOfWork _unitOfWork;

    public DeactivateSalaryComponentCommandHandler(
        ISalaryComponentRepository componentRepository,
        IEmployeeSalaryPackageRepository packageRepository,
        IUnitOfWork unitOfWork)
    {
        _componentRepository = componentRepository;
        _packageRepository = packageRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<bool> Handle(DeactivateSalaryComponentCommand request, CancellationToken cancellationToken)
    {
        var component = await _componentRepository.GetByIdAsync(request.ComponentId, cancellationToken);
        if (component is null)
        {
            throw new NotFoundException($"Salary component '{request.ComponentId}' was not found.");
        }

        if (await _packageRepository.HasActivePackagesUsingSalaryComponentAsync(request.ComponentId, cancellationToken))
        {
            throw new ConflictException(
                "Cannot deactivate salary component while active employee salary packages still reference it.");
        }

        component.Deactivate();
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return true;
    }
}
