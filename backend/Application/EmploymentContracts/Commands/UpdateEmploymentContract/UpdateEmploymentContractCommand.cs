using FluentValidation;
using FluentValidation.Results;
using SMIT.HR.Application.Abstractions.Messaging;
using SMIT.HR.Application.Abstractions.Persistence;
using SMIT.HR.Application.Common.Exceptions;
using SMIT.HR.Application.EmploymentContracts.Common;
using SMIT.HR.Application.EmploymentContracts.Dtos;
using SMIT.HR.Domain.EmploymentContracts.Enums;

namespace SMIT.HR.Application.EmploymentContracts.Commands.UpdateEmploymentContract;

public sealed record UpdateEmploymentContractCommand(
    Guid ContractId,
    Guid EmployeeId,
    string ContractNumber,
    ContractType ContractType,
    DateOnly StartDate,
    DateOnly? EndDate,
    decimal BasicSalary,
    decimal HousingAllowance,
    decimal TransportationAllowance,
    Guid? JobTitleId,
    Guid? DepartmentId,
    Guid? BranchId,
    string? Notes) : ICommand<EmploymentContractDto>;

public sealed class UpdateEmploymentContractCommandValidator : AbstractValidator<UpdateEmploymentContractCommand>
{
    public UpdateEmploymentContractCommandValidator()
    {
        RuleFor(x => x.ContractId).NotEmpty();
        RuleFor(x => x.EmployeeId).NotEmpty();
        RuleFor(x => x.ContractNumber).NotEmpty().MaximumLength(50);
        RuleFor(x => x.ContractType).IsInEnum();
        RuleFor(x => x.StartDate).NotEmpty();
        RuleFor(x => x.EndDate)
            .NotNull()
            .When(x => x.ContractType is ContractType.FixedTerm or ContractType.Temporary)
            .WithMessage("Fixed-term and temporary contracts require an end date.");
        RuleFor(x => x.EndDate)
            .Null()
            .When(x => x.ContractType == ContractType.Indefinite)
            .WithMessage("Indefinite contracts must not have an end date.");
        RuleFor(x => x.EndDate)
            .GreaterThanOrEqualTo(x => x.StartDate)
            .When(x => x.EndDate.HasValue);
        RuleFor(x => x.BasicSalary).GreaterThanOrEqualTo(0);
        RuleFor(x => x.HousingAllowance).GreaterThanOrEqualTo(0);
        RuleFor(x => x.TransportationAllowance).GreaterThanOrEqualTo(0);
        RuleFor(x => x.JobTitleId).NotEqual(Guid.Empty).When(x => x.JobTitleId.HasValue);
        RuleFor(x => x.DepartmentId).NotEqual(Guid.Empty).When(x => x.DepartmentId.HasValue);
        RuleFor(x => x.BranchId).NotEqual(Guid.Empty).When(x => x.BranchId.HasValue);
        RuleFor(x => x.Notes).MaximumLength(1000).When(x => !string.IsNullOrWhiteSpace(x.Notes));
    }
}

public sealed class UpdateEmploymentContractCommandHandler
    : ICommandHandler<UpdateEmploymentContractCommand, EmploymentContractDto>
{
    private readonly IEmploymentContractRepository _contractRepository;
    private readonly IEmployeeRepository _employeeRepository;
    private readonly IDepartmentRepository _departmentRepository;
    private readonly IBranchRepository _branchRepository;
    private readonly IJobTitleRepository _jobTitleRepository;
    private readonly IUnitOfWork _unitOfWork;

    public UpdateEmploymentContractCommandHandler(
        IEmploymentContractRepository contractRepository,
        IEmployeeRepository employeeRepository,
        IDepartmentRepository departmentRepository,
        IBranchRepository branchRepository,
        IJobTitleRepository jobTitleRepository,
        IUnitOfWork unitOfWork)
    {
        _contractRepository = contractRepository;
        _employeeRepository = employeeRepository;
        _departmentRepository = departmentRepository;
        _branchRepository = branchRepository;
        _jobTitleRepository = jobTitleRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<EmploymentContractDto> Handle(
        UpdateEmploymentContractCommand request,
        CancellationToken cancellationToken)
    {
        var contract = await _contractRepository.GetByIdAsync(request.ContractId, cancellationToken);
        if (contract is null)
        {
            throw new NotFoundException($"Employment contract '{request.ContractId}' was not found.");
        }

        if (await _contractRepository.ExistsByContractNumberAsync(
                request.ContractNumber,
                request.ContractId,
                cancellationToken))
        {
            throw new ConflictException($"Contract number '{request.ContractNumber}' already exists.");
        }

        if (request.EmployeeId != contract.EmployeeId)
        {
            ThrowValidationException(
                nameof(request.EmployeeId),
                "EmployeeId cannot be changed after contract creation.");
        }

        await EmploymentContractReferenceValidator.ValidateAsync(
            contract.EmployeeId,
            request.DepartmentId,
            request.BranchId,
            request.JobTitleId,
            _employeeRepository,
            _departmentRepository,
            _branchRepository,
            _jobTitleRepository,
            requireActiveOrganizationReferences: contract.IsActive,
            cancellationToken);

        if (contract.IsActive
            && await _contractRepository.HasActiveOverlapAsync(
                contract.EmployeeId,
                request.StartDate,
                request.EndDate,
                request.ContractId,
                cancellationToken))
        {
            ThrowValidationException(
                nameof(request.StartDate),
                "Active contract period overlaps another active contract for the same employee.");
        }

        contract.UpdateDetails(
            request.ContractNumber,
            request.ContractType,
            request.StartDate,
            request.EndDate,
            request.BasicSalary,
            request.HousingAllowance,
            request.TransportationAllowance,
            request.JobTitleId,
            request.DepartmentId,
            request.BranchId,
            request.Notes);

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return contract.ToDto();
    }

    private static void ThrowValidationException(string propertyName, string message)
    {
        throw new ValidationException(new[]
        {
            new ValidationFailure(propertyName, message)
        });
    }
}
