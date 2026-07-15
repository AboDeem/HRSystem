using FluentValidation;
using SMIT.HR.Application.Abstractions.Messaging;
using SMIT.HR.Application.Abstractions.Persistence;
using SMIT.HR.Application.Common.Exceptions;
using SMIT.HR.Application.Employees.Common;
using SMIT.HR.Application.Employees.Dtos;

namespace SMIT.HR.Application.Employees.Commands.AssignEmployeeManager;

public sealed record AssignEmployeeManagerCommand(
    Guid EmployeeId,
    Guid? ManagerEmployeeId) : ICommand<EmployeeDto>;

public sealed class AssignEmployeeManagerCommandValidator : AbstractValidator<AssignEmployeeManagerCommand>
{
    public AssignEmployeeManagerCommandValidator()
    {
        RuleFor(x => x.EmployeeId).NotEmpty();
        RuleFor(x => x.ManagerEmployeeId).NotEqual(Guid.Empty).When(x => x.ManagerEmployeeId.HasValue);
        RuleFor(x => x)
            .Must(x => !x.ManagerEmployeeId.HasValue || x.ManagerEmployeeId.Value != x.EmployeeId)
            .WithMessage("Manager cannot be the employee themself.");
    }
}

public sealed class AssignEmployeeManagerCommandHandler
    : ICommandHandler<AssignEmployeeManagerCommand, EmployeeDto>
{
    private readonly IEmployeeRepository _employeeRepository;
    private readonly IUnitOfWork _unitOfWork;

    public AssignEmployeeManagerCommandHandler(
        IEmployeeRepository employeeRepository,
        IUnitOfWork unitOfWork)
    {
        _employeeRepository = employeeRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<EmployeeDto> Handle(
        AssignEmployeeManagerCommand request,
        CancellationToken cancellationToken)
    {
        var employee = await _employeeRepository.GetByIdAsync(request.EmployeeId, cancellationToken);
        if (employee is null)
        {
            throw new NotFoundException($"Employee '{request.EmployeeId}' was not found.");
        }

        if (request.ManagerEmployeeId.HasValue)
        {
            if (!await _employeeRepository.ExistsByIdAsync(request.ManagerEmployeeId.Value, cancellationToken))
            {
                throw new NotFoundException($"Manager employee '{request.ManagerEmployeeId}' was not found.");
            }

            if (await _employeeRepository.WouldCreateManagerCycleAsync(
                    request.EmployeeId,
                    request.ManagerEmployeeId.Value,
                    cancellationToken))
            {
                throw new ConflictException("Manager assignment would create a reporting cycle.");
            }
        }

        employee.AssignManager(request.ManagerEmployeeId);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return employee.ToDto();
    }
}
