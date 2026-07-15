using FluentValidation;
using SMIT.HR.Application.Abstractions.Messaging;
using SMIT.HR.Application.Abstractions.Persistence;
using SMIT.HR.Application.Common.Exceptions;
using SMIT.HR.Application.Payroll.Common;
using SMIT.HR.Application.Payroll.Dtos;
using SMIT.HR.Domain.Payroll;
using SMIT.HR.Domain.Payroll.Enums;

namespace SMIT.HR.Application.Payroll.SalaryComponents.Commands.CreateSalaryComponent;

public sealed record CreateSalaryComponentCommand(
    string Code,
    string NameEnglish,
    string NameArabic,
    SalaryComponentType Type,
    SalaryComponentCategory Category,
    bool IsFixed,
    decimal DefaultAmount,
    string? Description) : ICommand<SalaryComponentDto>;

public sealed class CreateSalaryComponentCommandValidator : AbstractValidator<CreateSalaryComponentCommand>
{
    public CreateSalaryComponentCommandValidator()
    {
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

public sealed class CreateSalaryComponentCommandHandler
    : ICommandHandler<CreateSalaryComponentCommand, SalaryComponentDto>
{
    private readonly ISalaryComponentRepository _componentRepository;
    private readonly IUnitOfWork _unitOfWork;

    public CreateSalaryComponentCommandHandler(
        ISalaryComponentRepository componentRepository,
        IUnitOfWork unitOfWork)
    {
        _componentRepository = componentRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<SalaryComponentDto> Handle(
        CreateSalaryComponentCommand request,
        CancellationToken cancellationToken)
    {
        if (await _componentRepository.ExistsByCodeAsync(request.Code, null, cancellationToken))
        {
            throw new ConflictException($"Salary component code '{request.Code}' already exists.");
        }

        var component = SalaryComponent.Create(
            request.Code,
            request.NameEnglish,
            request.NameArabic,
            request.Type,
            request.Category,
            request.IsFixed,
            request.DefaultAmount,
            request.Description);

        await _componentRepository.AddAsync(component, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return component.ToDto();
    }
}
