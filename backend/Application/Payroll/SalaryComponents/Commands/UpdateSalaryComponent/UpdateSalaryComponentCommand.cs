using FluentValidation;
using SMIT.HR.Application.Abstractions.Messaging;
using SMIT.HR.Application.Abstractions.Persistence;
using SMIT.HR.Application.Common.Exceptions;
using SMIT.HR.Application.Payroll.Common;
using SMIT.HR.Application.Payroll.Dtos;
using SMIT.HR.Domain.Payroll.Enums;

namespace SMIT.HR.Application.Payroll.SalaryComponents.Commands.UpdateSalaryComponent;

public sealed record UpdateSalaryComponentCommand(
    Guid ComponentId,
    string Code,
    string NameEnglish,
    string NameArabic,
    SalaryComponentType Type,
    SalaryComponentCategory Category,
    bool IsFixed,
    decimal DefaultAmount,
    string? Description,
    bool IsActive) : ICommand<SalaryComponentDto>;

public sealed class UpdateSalaryComponentCommandValidator : AbstractValidator<UpdateSalaryComponentCommand>
{
    public UpdateSalaryComponentCommandValidator()
    {
        RuleFor(x => x.ComponentId).NotEmpty();
        RuleFor(x => x.Code).NotEmpty().MaximumLength(30);
        RuleFor(x => x.NameEnglish).NotEmpty().MaximumLength(150);
        RuleFor(x => x.NameArabic).NotEmpty().MaximumLength(150);
        RuleFor(x => x.Type).IsInEnum();
        RuleFor(x => x.Category).IsInEnum();
        RuleFor(x => x.DefaultAmount).GreaterThanOrEqualTo(0);
        RuleFor(x => x.Description).MaximumLength(500).When(x => !string.IsNullOrWhiteSpace(x.Description));
        RuleFor(x => x)
            .Must(x => IsTypeCategoryValid(x.Type, x.Category))
            .WithMessage("Salary component type and category are not consistent.");
    }

    private static bool IsTypeCategoryValid(SalaryComponentType type, SalaryComponentCategory category)
    {
        return category == SalaryComponentCategory.OtherDeduction
            ? type == SalaryComponentType.Deduction
            : type == SalaryComponentType.Earning;
    }
}

public sealed class UpdateSalaryComponentCommandHandler
    : ICommandHandler<UpdateSalaryComponentCommand, SalaryComponentDto>
{
    private readonly ISalaryComponentRepository _componentRepository;
    private readonly IEmployeeSalaryPackageRepository _packageRepository;
    private readonly IUnitOfWork _unitOfWork;

    public UpdateSalaryComponentCommandHandler(
        ISalaryComponentRepository componentRepository,
        IEmployeeSalaryPackageRepository packageRepository,
        IUnitOfWork unitOfWork)
    {
        _componentRepository = componentRepository;
        _packageRepository = packageRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<SalaryComponentDto> Handle(
        UpdateSalaryComponentCommand request,
        CancellationToken cancellationToken)
    {
        var component = await _componentRepository.GetByIdAsync(request.ComponentId, cancellationToken);
        if (component is null)
        {
            throw new NotFoundException($"Salary component '{request.ComponentId}' was not found.");
        }

        if (await _componentRepository.ExistsByCodeAsync(request.Code, request.ComponentId, cancellationToken))
        {
            throw new ConflictException($"Salary component code '{request.Code}' already exists.");
        }

        component.UpdateDetails(
            request.Code,
            request.NameEnglish,
            request.NameArabic,
            request.Type,
            request.Category,
            request.IsFixed,
            request.DefaultAmount,
            request.Description);

        if (!request.IsActive
            && await _packageRepository.HasActivePackagesUsingSalaryComponentAsync(request.ComponentId, cancellationToken))
        {
            throw new ConflictException(
                "Cannot deactivate salary component while active employee salary packages still reference it.");
        }

        if (request.IsActive)
        {
            component.Activate();
        }
        else
        {
            component.Deactivate();
        }

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return component.ToDto();
    }
}
