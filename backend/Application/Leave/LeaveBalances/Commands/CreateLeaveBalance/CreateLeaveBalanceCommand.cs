using FluentValidation;
using SMIT.HR.Application.Abstractions.Messaging;
using SMIT.HR.Application.Abstractions.Persistence;
using SMIT.HR.Application.Common.Exceptions;
using SMIT.HR.Application.Leave.Common;
using SMIT.HR.Application.Leave.Dtos;
using SMIT.HR.Domain.Leave;

namespace SMIT.HR.Application.Leave.LeaveBalances.Commands.CreateLeaveBalance;

public sealed record CreateLeaveBalanceCommand(
    Guid EmployeeId,
    Guid LeaveTypeId,
    int Year,
    decimal OpeningBalanceDays,
    decimal AccruedBalanceDays,
    decimal UsedBalanceDays,
    decimal AdjustmentBalanceDays) : ICommand<LeaveBalanceDto>;

public sealed class CreateLeaveBalanceCommandValidator : AbstractValidator<CreateLeaveBalanceCommand>
{
    public CreateLeaveBalanceCommandValidator()
    {
        RuleFor(x => x.EmployeeId).NotEmpty();
        RuleFor(x => x.LeaveTypeId).NotEmpty();
        RuleFor(x => x.Year).InclusiveBetween(2000, 2100);
        RuleFor(x => x.OpeningBalanceDays).GreaterThanOrEqualTo(0);
        RuleFor(x => x.AccruedBalanceDays).GreaterThanOrEqualTo(0);
        RuleFor(x => x.UsedBalanceDays).GreaterThanOrEqualTo(0);
    }
}

public sealed class CreateLeaveBalanceCommandHandler : ICommandHandler<CreateLeaveBalanceCommand, LeaveBalanceDto>
{
    private readonly IEmployeeRepository _employeeRepository;
    private readonly ILeaveBalanceRepository _leaveBalanceRepository;
    private readonly ILeaveTypeRepository _leaveTypeRepository;
    private readonly IUnitOfWork _unitOfWork;

    public CreateLeaveBalanceCommandHandler(
        IEmployeeRepository employeeRepository,
        ILeaveBalanceRepository leaveBalanceRepository,
        ILeaveTypeRepository leaveTypeRepository,
        IUnitOfWork unitOfWork)
    {
        _employeeRepository = employeeRepository;
        _leaveBalanceRepository = leaveBalanceRepository;
        _leaveTypeRepository = leaveTypeRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<LeaveBalanceDto> Handle(CreateLeaveBalanceCommand request, CancellationToken cancellationToken)
    {
        if (!await _employeeRepository.ExistsByIdAsync(request.EmployeeId, cancellationToken))
        {
            throw new NotFoundException($"Employee '{request.EmployeeId}' was not found.");
        }

        var leaveType = await _leaveTypeRepository.GetByIdReadOnlyAsync(request.LeaveTypeId, cancellationToken);
        if (leaveType is null)
        {
            throw new NotFoundException($"Leave type '{request.LeaveTypeId}' was not found.");
        }

        if (!leaveType.IsActive)
        {
            throw new ConflictException($"Leave type '{request.LeaveTypeId}' is inactive.");
        }

        if (await _leaveBalanceRepository.ExistsAsync(request.EmployeeId, request.LeaveTypeId, request.Year, null, cancellationToken))
        {
            throw new ConflictException("Leave balance already exists for this employee, leave type, and year.");
        }

        var balance = LeaveBalance.Create(
            request.EmployeeId,
            request.LeaveTypeId,
            request.Year,
            request.OpeningBalanceDays,
            request.AccruedBalanceDays,
            request.UsedBalanceDays,
            request.AdjustmentBalanceDays);

        await _leaveBalanceRepository.AddAsync(balance, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return balance.ToDto();
    }
}
