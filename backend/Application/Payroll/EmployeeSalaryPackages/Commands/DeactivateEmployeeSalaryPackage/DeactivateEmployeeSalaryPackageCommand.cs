using FluentValidation;
using SMIT.HR.Application.Abstractions.Messaging;
using SMIT.HR.Application.Abstractions.Persistence;
using SMIT.HR.Application.Common.Exceptions;

namespace SMIT.HR.Application.Payroll.EmployeeSalaryPackages.Commands.DeactivateEmployeeSalaryPackage;

public sealed record DeactivateEmployeeSalaryPackageCommand(Guid PackageId) : ICommand<bool>;

public sealed class DeactivateEmployeeSalaryPackageCommandValidator
    : AbstractValidator<DeactivateEmployeeSalaryPackageCommand>
{
    public DeactivateEmployeeSalaryPackageCommandValidator()
    {
        RuleFor(x => x.PackageId).NotEmpty();
    }
}

public sealed class DeactivateEmployeeSalaryPackageCommandHandler
    : ICommandHandler<DeactivateEmployeeSalaryPackageCommand, bool>
{
    private readonly IEmployeeSalaryPackageRepository _packageRepository;
    private readonly IUnitOfWork _unitOfWork;

    public DeactivateEmployeeSalaryPackageCommandHandler(
        IEmployeeSalaryPackageRepository packageRepository,
        IUnitOfWork unitOfWork)
    {
        _packageRepository = packageRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<bool> Handle(
        DeactivateEmployeeSalaryPackageCommand request,
        CancellationToken cancellationToken)
    {
        var package = await _packageRepository.GetByIdAsync(request.PackageId, cancellationToken);
        if (package is null)
        {
            throw new NotFoundException($"Employee salary package '{request.PackageId}' was not found.");
        }

        package.Deactivate();
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return true;
    }
}
