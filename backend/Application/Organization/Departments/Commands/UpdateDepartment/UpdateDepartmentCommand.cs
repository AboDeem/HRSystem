using FluentValidation;
using SMIT.HR.Application.Abstractions.Messaging;
using SMIT.HR.Application.Abstractions.Persistence;
using SMIT.HR.Application.Common.Exceptions;
using SMIT.HR.Application.Organization.Common;
using SMIT.HR.Application.Organization.Dtos;

namespace SMIT.HR.Application.Organization.Departments.Commands.UpdateDepartment;

public sealed record UpdateDepartmentCommand(
    Guid DepartmentId,
    string Code,
    string NameEnglish,
    string NameArabic,
    string? Description,
    bool IsActive) : ICommand<DepartmentDto>;

public sealed class UpdateDepartmentCommandValidator : AbstractValidator<UpdateDepartmentCommand>
{
    public UpdateDepartmentCommandValidator()
    {
        RuleFor(x => x.DepartmentId).NotEmpty();
        RuleFor(x => x.Code).NotEmpty().MaximumLength(20);
        RuleFor(x => x.NameEnglish).NotEmpty().MaximumLength(150);
        RuleFor(x => x.NameArabic).NotEmpty().MaximumLength(150);
        RuleFor(x => x.Description).MaximumLength(500).When(x => !string.IsNullOrWhiteSpace(x.Description));
    }
}

public sealed class UpdateDepartmentCommandHandler : ICommandHandler<UpdateDepartmentCommand, DepartmentDto>
{
    private readonly IDepartmentRepository _departmentRepository;
    private readonly IUnitOfWork _unitOfWork;

    public UpdateDepartmentCommandHandler(IDepartmentRepository departmentRepository, IUnitOfWork unitOfWork)
    {
        _departmentRepository = departmentRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<DepartmentDto> Handle(UpdateDepartmentCommand request, CancellationToken cancellationToken)
    {
        var department = await _departmentRepository.GetByIdAsync(request.DepartmentId, cancellationToken);
        if (department is null)
        {
            throw new NotFoundException($"Department '{request.DepartmentId}' was not found.");
        }

        if (await _departmentRepository.ExistsByCodeAsync(request.Code, request.DepartmentId, cancellationToken))
        {
            throw new ConflictException($"Department code '{request.Code}' already exists.");
        }

        department.UpdateDetails(request.Code, request.NameEnglish, request.NameArabic, request.Description);
        if (request.IsActive)
        {
            department.Activate();
        }
        else
        {
            department.Deactivate();
        }

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return department.ToDto();
    }
}
