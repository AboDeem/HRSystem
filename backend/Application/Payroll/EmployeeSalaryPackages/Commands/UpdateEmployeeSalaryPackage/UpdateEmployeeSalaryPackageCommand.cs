using FluentValidation;
using FluentValidation.Results;
using SMIT.HR.Application.Abstractions.Messaging;
using SMIT.HR.Application.Abstractions.Persistence;
using SMIT.HR.Application.Common.Exceptions;
using SMIT.HR.Application.Payroll.Common;
using SMIT.HR.Application.Payroll.Dtos;
using SMIT.HR.Domain.Payroll;
using SMIT.HR.Domain.Payroll.Enums;

namespace SMIT.HR.Application.Payroll.EmployeeSalaryPackages.Commands.UpdateEmployeeSalaryPackage;

public sealed record UpdateEmployeeSalaryPackageCommand(
    Guid PackageId,
    Guid EmployeeId,
    Guid PayrollGroupId,
    DateOnly EffectiveFrom,
    DateOnly? EffectiveTo,
    bool IsActive,
    IReadOnlyCollection<EmployeeSalaryPackageComponentInput> Components,
    string? Notes) : ICommand<EmployeeSalaryPackageDto>;

public sealed class UpdateEmployeeSalaryPackageCommandValidator
    : AbstractValidator<UpdateEmployeeSalaryPackageCommand>
{
    public UpdateEmployeeSalaryPackageCommandValidator()
    {
        RuleFor(x => x.PackageId).NotEmpty();
        RuleFor(x => x.EmployeeId).NotEmpty();
        RuleFor(x => x.PayrollGroupId).NotEmpty();
        RuleFor(x => x.EffectiveFrom).NotEmpty();
        RuleFor(x => x.EffectiveTo)
            .GreaterThanOrEqualTo(x => x.EffectiveFrom)
            .When(x => x.EffectiveTo.HasValue);
        RuleFor(x => x.Components).NotEmpty();
        RuleForEach(x => x.Components).ChildRules(component =>
        {
            component.RuleFor(x => x.SalaryComponentId).NotEmpty();
            component.RuleFor(x => x.Amount).GreaterThanOrEqualTo(0);
        });
        RuleFor(x => x.Components)
            .Must(components => components.Select(component => component.SalaryComponentId).Distinct().Count() == components.Count)
            .When(x => x.Components.Count != 0)
            .WithMessage("Salary package components cannot be duplicated.");
        RuleFor(x => x.Notes).MaximumLength(1000).When(x => !string.IsNullOrWhiteSpace(x.Notes));
    }
}

public sealed class UpdateEmployeeSalaryPackageCommandHandler
    : ICommandHandler<UpdateEmployeeSalaryPackageCommand, EmployeeSalaryPackageDto>
{
    private readonly IEmployeeSalaryPackageRepository _packageRepository;
    private readonly IPayrollGroupRepository _groupRepository;
    private readonly ISalaryComponentRepository _componentRepository;
    private readonly IUnitOfWork _unitOfWork;

    public UpdateEmployeeSalaryPackageCommandHandler(
        IEmployeeSalaryPackageRepository packageRepository,
        IPayrollGroupRepository groupRepository,
        ISalaryComponentRepository componentRepository,
        IUnitOfWork unitOfWork)
    {
        _packageRepository = packageRepository;
        _groupRepository = groupRepository;
        _componentRepository = componentRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<EmployeeSalaryPackageDto> Handle(
        UpdateEmployeeSalaryPackageCommand request,
        CancellationToken cancellationToken)
    {
        var package = await _packageRepository.GetByIdAsync(request.PackageId, cancellationToken);
        if (package is null)
        {
            throw new NotFoundException($"Employee salary package '{request.PackageId}' was not found.");
        }

        if (request.EmployeeId != package.EmployeeId)
        {
            ThrowValidationException(
                nameof(request.EmployeeId),
                "EmployeeId cannot be changed after salary package creation.");
        }

        var packageComponents = await ValidateReferencesAsync(
            request.PayrollGroupId,
            request.Components,
            requireActivePayrollGroup: request.IsActive,
            cancellationToken);

        ValidatePackageComposition(request.Components, packageComponents, request.IsActive);

        if (request.IsActive
            && await _packageRepository.HasActiveOverlapAsync(
                package.EmployeeId,
                request.EffectiveFrom,
                request.EffectiveTo,
                request.PackageId,
                cancellationToken))
        {
            ThrowValidationException(
                nameof(request.EffectiveFrom),
                "Active salary package period overlaps another active package for the same employee.");
        }

        package.UpdateDetails(
            request.PayrollGroupId,
            request.EffectiveFrom,
            request.EffectiveTo,
            request.IsActive,
            request.Components.Select(component =>
                EmployeeSalaryPackageComponent.Create(component.SalaryComponentId, component.Amount)),
            request.Notes);

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return package.ToDto();
    }

    private async Task<IReadOnlyCollection<SalaryComponent>> ValidateReferencesAsync(
        Guid payrollGroupId,
        IReadOnlyCollection<EmployeeSalaryPackageComponentInput> components,
        bool requireActivePayrollGroup,
        CancellationToken cancellationToken)
    {
        var group = await _groupRepository.GetByIdReadOnlyAsync(payrollGroupId, cancellationToken);
        if (group is null)
        {
            throw new NotFoundException($"Payroll group '{payrollGroupId}' was not found.");
        }

        if (requireActivePayrollGroup && !group.IsActive)
        {
            ThrowValidationException(nameof(payrollGroupId), "Active salary packages require an active payroll group.");
        }

        var loadedComponents = new List<SalaryComponent>(components.Count);
        foreach (var componentInput in components)
        {
            var component = await _componentRepository.GetByIdReadOnlyAsync(
                componentInput.SalaryComponentId,
                cancellationToken);

            if (component is null)
            {
                throw new NotFoundException($"Salary component '{componentInput.SalaryComponentId}' was not found.");
            }

            if (!component.IsActive)
            {
                ThrowValidationException(
                    nameof(componentInput.SalaryComponentId),
                    "Assigned salary components must be active.");
            }

            loadedComponents.Add(component);
        }

        return loadedComponents;
    }

    private static void ValidatePackageComposition(
        IReadOnlyCollection<EmployeeSalaryPackageComponentInput> components,
        IReadOnlyCollection<SalaryComponent> loadedComponents,
        bool isPackageActive)
    {
        if (isPackageActive)
        {
            var basicSalaryCount = loadedComponents.Count(component =>
                component.Category == SalaryComponentCategory.BasicSalary);

            if (basicSalaryCount == 0)
            {
                ThrowValidationException(
                    nameof(EmployeeSalaryPackageComponentInput.SalaryComponentId),
                    "Active salary packages must contain one BasicSalary component.");
            }

            if (basicSalaryCount > 1)
            {
                ThrowValidationException(
                    nameof(EmployeeSalaryPackageComponentInput.SalaryComponentId),
                    "Active salary packages cannot contain more than one BasicSalary component.");
            }
        }

        foreach (var componentInput in components)
        {
            var referencedComponent = loadedComponents.Single(
                component => component.Id == componentInput.SalaryComponentId);

            if (referencedComponent.IsFixed
                && componentInput.Amount != referencedComponent.DefaultAmount)
            {
                ThrowValidationException(
                    nameof(componentInput.Amount),
                    $"The assigned amount for fixed component '{referencedComponent.Code}' must equal its default amount {referencedComponent.DefaultAmount}."
                );
            }
        }
    }

    private static void ThrowValidationException(string propertyName, string message)
    {
        throw new ValidationException(new[]
        {
            new ValidationFailure(propertyName, message)
        });
    }
}
