using FluentValidation;
using FluentValidation.Results;
using SMIT.HR.Application.Abstractions.Messaging;
using SMIT.HR.Application.Abstractions.Persistence;
using SMIT.HR.Application.Common.Exceptions;
using SMIT.HR.Application.Payroll.Common;
using SMIT.HR.Application.Payroll.Dtos;
using SMIT.HR.Domain.Payroll;
using SMIT.HR.Domain.Payroll.Enums;

namespace SMIT.HR.Application.Payroll.EmployeeSalaryPackages.Commands.CreateEmployeeSalaryPackage;

public sealed record CreateEmployeeSalaryPackageCommand(
    Guid EmployeeId,
    Guid PayrollGroupId,
    DateOnly EffectiveFrom,
    DateOnly? EffectiveTo,
    IReadOnlyCollection<EmployeeSalaryPackageComponentInput> Components,
    string? Notes) : ICommand<EmployeeSalaryPackageDto>;

public sealed class CreateEmployeeSalaryPackageCommandValidator
    : AbstractValidator<CreateEmployeeSalaryPackageCommand>
{
    public CreateEmployeeSalaryPackageCommandValidator()
    {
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

public sealed class CreateEmployeeSalaryPackageCommandHandler
    : ICommandHandler<CreateEmployeeSalaryPackageCommand, EmployeeSalaryPackageDto>
{
    private readonly IEmployeeSalaryPackageRepository _packageRepository;
    private readonly IEmployeeRepository _employeeRepository;
    private readonly IPayrollGroupRepository _groupRepository;
    private readonly ISalaryComponentRepository _componentRepository;
    private readonly IUnitOfWork _unitOfWork;

    public CreateEmployeeSalaryPackageCommandHandler(
        IEmployeeSalaryPackageRepository packageRepository,
        IEmployeeRepository employeeRepository,
        IPayrollGroupRepository groupRepository,
        ISalaryComponentRepository componentRepository,
        IUnitOfWork unitOfWork)
    {
        _packageRepository = packageRepository;
        _employeeRepository = employeeRepository;
        _groupRepository = groupRepository;
        _componentRepository = componentRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<EmployeeSalaryPackageDto> Handle(
        CreateEmployeeSalaryPackageCommand request,
        CancellationToken cancellationToken)
    {
        var packageComponents = await ValidateReferencesAsync(
            request.EmployeeId,
            request.PayrollGroupId,
            request.Components,
            requireActivePayrollGroup: true,
            cancellationToken);

        ValidatePackageComposition(request.Components, packageComponents, isPackageActive: true);

        return await _unitOfWork.ExecuteInTransactionAsync(async ct =>
        {
            if (await _packageRepository.HasActiveOverlapAsync(
                    request.EmployeeId,
                    request.EffectiveFrom,
                    request.EffectiveTo,
                    null,
                    ct))
            {
                ThrowValidationException(
                    nameof(request.EffectiveFrom),
                    "Active salary package period overlaps another active package for the same employee.");
            }

            var package = EmployeeSalaryPackage.Create(
                request.EmployeeId,
                request.PayrollGroupId,
                request.EffectiveFrom,
                request.EffectiveTo,
                request.Components.Select(component =>
                    EmployeeSalaryPackageComponent.Create(component.SalaryComponentId, component.Amount)),
                request.Notes);

            await _packageRepository.AddAsync(package, ct);
            await _unitOfWork.SaveChangesAsync(ct);

            return package.ToDto();
        }, cancellationToken);
    }

    private async Task<IReadOnlyCollection<SalaryComponent>> ValidateReferencesAsync(
        Guid employeeId,
        Guid payrollGroupId,
        IReadOnlyCollection<EmployeeSalaryPackageComponentInput> components,
        bool requireActivePayrollGroup,
        CancellationToken cancellationToken)
    {
        if (await _employeeRepository.GetByIdReadOnlyAsync(employeeId, cancellationToken) is null)
        {
            throw new NotFoundException($"Employee '{employeeId}' was not found.");
        }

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
