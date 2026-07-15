using FluentValidation;
using SMIT.HR.Application.Abstractions.Messaging;
using SMIT.HR.Application.Abstractions.Persistence;
using SMIT.HR.Application.Common.Exceptions;
using SMIT.HR.Application.Employees.Common;
using SMIT.HR.Application.Employees.Dtos;
using SMIT.HR.Domain.Employees.Enums;
using SMIT.HR.Domain.Employees.ValueObjects;

namespace SMIT.HR.Application.Employees.Commands.UpdateEmployee;

public sealed record UpdateEmployeeCommand(
    Guid EmployeeId,
    string EmployeeNumber,
    string FullNameEnglish,
    string FullNameArabic,
    DocumentType DocumentType,
    string DocumentNumber,
    DateOnly DateOfBirth,
    DateOnly HireDate,
    Gender Gender,
    bool IsSaudiNational,
    bool IsGosiEligible,
    string WorkEmail,
    string? PersonalEmail,
    string MobileNumber,
    string DepartmentCode,
    string DepartmentName,
    string JobTitle,
    string? WorkLocation,
    Guid? ManagerEmployeeId,
    Guid? DepartmentId,
    Guid? BranchId,
    Guid? JobTitleId,
    string BankName,
    string Iban) : ICommand<EmployeeDto>;

public sealed class UpdateEmployeeCommandValidator : AbstractValidator<UpdateEmployeeCommand>
{
    public UpdateEmployeeCommandValidator()
    {
        RuleFor(x => x.EmployeeId).NotEmpty();
        RuleFor(x => x.EmployeeNumber).NotEmpty().MaximumLength(20);
        RuleFor(x => x.FullNameEnglish).NotEmpty().MaximumLength(200);
        RuleFor(x => x.FullNameArabic).NotEmpty().MaximumLength(200);
        RuleFor(x => x.DocumentType).IsInEnum();
        RuleFor(x => x.DocumentNumber).NotEmpty().MaximumLength(20);
        RuleFor(x => x.DateOfBirth).LessThan(DateOnly.FromDateTime(DateTime.UtcNow));
        RuleFor(x => x.HireDate).GreaterThan(x => x.DateOfBirth);
        RuleFor(x => x.Gender).IsInEnum();
        RuleFor(x => x.WorkEmail).NotEmpty().EmailAddress().MaximumLength(256);
        RuleFor(x => x.PersonalEmail).EmailAddress().MaximumLength(256).When(x => !string.IsNullOrWhiteSpace(x.PersonalEmail));
        RuleFor(x => x.MobileNumber).NotEmpty().MaximumLength(20);
        RuleFor(x => x.DepartmentCode).NotEmpty().MaximumLength(20);
        RuleFor(x => x.DepartmentName).NotEmpty().MaximumLength(150);
        RuleFor(x => x.JobTitle).NotEmpty().MaximumLength(150);
        RuleFor(x => x.WorkLocation).MaximumLength(150).When(x => !string.IsNullOrWhiteSpace(x.WorkLocation));
        RuleFor(x => x.ManagerEmployeeId).NotEqual(Guid.Empty).When(x => x.ManagerEmployeeId.HasValue);
        RuleFor(x => x)
            .Must(x => !x.ManagerEmployeeId.HasValue || x.ManagerEmployeeId.Value != x.EmployeeId)
            .WithMessage("Manager cannot be the employee themself.");
        RuleFor(x => x.DepartmentId).NotEqual(Guid.Empty).When(x => x.DepartmentId.HasValue);
        RuleFor(x => x.BranchId).NotEqual(Guid.Empty).When(x => x.BranchId.HasValue);
        RuleFor(x => x.JobTitleId).NotEqual(Guid.Empty).When(x => x.JobTitleId.HasValue);
        RuleFor(x => x.BankName).NotEmpty().MaximumLength(150);
        RuleFor(x => x.Iban).NotEmpty().Length(24).Matches("^SA[0-9A-Z]{22}$");
    }
}

public sealed class UpdateEmployeeCommandHandler : ICommandHandler<UpdateEmployeeCommand, EmployeeDto>
{
    private readonly IEmployeeRepository _employeeRepository;
    private readonly IDepartmentRepository _departmentRepository;
    private readonly IBranchRepository _branchRepository;
    private readonly IJobTitleRepository _jobTitleRepository;
    private readonly IUnitOfWork _unitOfWork;

    public UpdateEmployeeCommandHandler(
        IEmployeeRepository employeeRepository,
        IDepartmentRepository departmentRepository,
        IBranchRepository branchRepository,
        IJobTitleRepository jobTitleRepository,
        IUnitOfWork unitOfWork)
    {
        _employeeRepository = employeeRepository;
        _departmentRepository = departmentRepository;
        _branchRepository = branchRepository;
        _jobTitleRepository = jobTitleRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<EmployeeDto> Handle(UpdateEmployeeCommand request, CancellationToken cancellationToken)
    {
        var employee = await _employeeRepository.GetByIdAsync(request.EmployeeId, cancellationToken);
        if (employee is null)
        {
            throw new NotFoundException($"Employee '{request.EmployeeId}' was not found.");
        }

        if (await _employeeRepository.ExistsByEmployeeNumberAsync(
                request.EmployeeNumber,
                request.EmployeeId,
                cancellationToken))
        {
            throw new ConflictException($"Employee number '{request.EmployeeNumber}' already exists.");
        }

        if (await _employeeRepository.ExistsByIdentityDocumentAsync(
                request.DocumentType,
                request.DocumentNumber,
                request.EmployeeId,
                cancellationToken))
        {
            throw new ConflictException("Another employee already uses the provided identity document.");
        }

        await ValidateOrganizationReferencesAsync(request, cancellationToken);
        await ValidateManagerReferenceAsync(request.EmployeeId, request.ManagerEmployeeId, cancellationToken);

        employee.UpdateEmployeeNumber(request.EmployeeNumber);
        employee.UpdateProfile(
            new LocalizedName(request.FullNameEnglish, request.FullNameArabic),
            new NationalIdentifier(request.DocumentType, request.DocumentNumber),
            new EmployeeBankAccount(request.BankName, request.Iban),
            request.DateOfBirth,
            request.HireDate,
            request.Gender,
            request.IsSaudiNational,
            request.IsGosiEligible,
            request.WorkEmail,
            request.PersonalEmail,
            request.MobileNumber,
            request.DepartmentCode,
            request.DepartmentName,
            request.JobTitle,
            request.WorkLocation,
            request.ManagerEmployeeId,
            request.DepartmentId,
            request.BranchId,
            request.JobTitleId);

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return employee.ToDto();
    }

    private async Task ValidateOrganizationReferencesAsync(
        UpdateEmployeeCommand request,
        CancellationToken cancellationToken)
    {
        if (request.DepartmentId.HasValue
            && await _departmentRepository.GetByIdReadOnlyAsync(request.DepartmentId.Value, cancellationToken) is null)
        {
            throw new NotFoundException($"Department '{request.DepartmentId}' was not found.");
        }

        if (request.BranchId.HasValue
            && await _branchRepository.GetByIdReadOnlyAsync(request.BranchId.Value, cancellationToken) is null)
        {
            throw new NotFoundException($"Branch '{request.BranchId}' was not found.");
        }

        if (request.JobTitleId.HasValue
            && await _jobTitleRepository.GetByIdReadOnlyAsync(request.JobTitleId.Value, cancellationToken) is null)
        {
            throw new NotFoundException($"Job title '{request.JobTitleId}' was not found.");
        }
    }

    private async Task ValidateManagerReferenceAsync(
        Guid employeeId,
        Guid? managerEmployeeId,
        CancellationToken cancellationToken)
    {
        if (!managerEmployeeId.HasValue)
        {
            return;
        }

        if (!await _employeeRepository.ExistsByIdAsync(managerEmployeeId.Value, cancellationToken))
        {
            throw new NotFoundException($"Manager employee '{managerEmployeeId}' was not found.");
        }

        if (await _employeeRepository.WouldCreateManagerCycleAsync(
                employeeId,
                managerEmployeeId.Value,
                cancellationToken))
        {
            throw new ConflictException("Manager assignment would create a reporting cycle.");
        }
    }
}
