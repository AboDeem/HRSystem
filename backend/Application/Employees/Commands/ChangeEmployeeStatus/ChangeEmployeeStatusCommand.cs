using FluentValidation;
using SMIT.HR.Application.Abstractions.Messaging;
using SMIT.HR.Application.Abstractions.Persistence;
using SMIT.HR.Application.Common.Exceptions;
using SMIT.HR.Application.Employees.Common;
using SMIT.HR.Application.Employees.Dtos;
using SMIT.HR.Domain.Employees.Enums;

namespace SMIT.HR.Application.Employees.Commands.ChangeEmployeeStatus;

public sealed record ChangeEmployeeStatusCommand(
    Guid EmployeeId,
    EmploymentStatus Status,
    DateOnly? TerminationDate) : ICommand<EmployeeDto>;

public sealed class ChangeEmployeeStatusCommandValidator : AbstractValidator<ChangeEmployeeStatusCommand>
{
    public ChangeEmployeeStatusCommandValidator()
    {
        RuleFor(x => x.EmployeeId).NotEmpty();
        RuleFor(x => x.Status).IsInEnum();
        RuleFor(x => x.TerminationDate)
            .NotNull()
            .When(x => x.Status == EmploymentStatus.Terminated);
    }
}

public sealed class ChangeEmployeeStatusCommandHandler : ICommandHandler<ChangeEmployeeStatusCommand, EmployeeDto>
{
    private readonly IEmployeeRepository _employeeRepository;
    private readonly IUnitOfWork _unitOfWork;

    public ChangeEmployeeStatusCommandHandler(IEmployeeRepository employeeRepository, IUnitOfWork unitOfWork)
    {
        _employeeRepository = employeeRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<EmployeeDto> Handle(ChangeEmployeeStatusCommand request, CancellationToken cancellationToken)
    {
        var employee = await _employeeRepository.GetByIdAsync(request.EmployeeId, cancellationToken);
        if (employee is null)
        {
            throw new NotFoundException($"Employee '{request.EmployeeId}' was not found.");
        }

        employee.ChangeStatus(request.Status, request.TerminationDate);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return employee.ToDto();
    }
}
