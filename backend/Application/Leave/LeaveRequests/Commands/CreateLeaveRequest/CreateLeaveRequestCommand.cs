using FluentValidation;
using SMIT.HR.Application.Abstractions.Messaging;
using SMIT.HR.Application.Abstractions.Persistence;
using SMIT.HR.Application.Common.Exceptions;
using SMIT.HR.Application.Leave.Common;
using SMIT.HR.Application.Leave.Dtos;
using SMIT.HR.Domain.Leave;

namespace SMIT.HR.Application.Leave.LeaveRequests.Commands.CreateLeaveRequest;

public sealed record CreateLeaveRequestCommand(
    Guid EmployeeId,
    Guid LeaveTypeId,
    DateOnly StartDate,
    DateOnly EndDate,
    decimal TotalDays,
    string? Notes) : ICommand<LeaveRequestDto>;

public sealed class CreateLeaveRequestCommandValidator : AbstractValidator<CreateLeaveRequestCommand>
{
    public CreateLeaveRequestCommandValidator()
    {
        RuleFor(x => x.EmployeeId).NotEmpty();
        RuleFor(x => x.LeaveTypeId).NotEmpty();
        RuleFor(x => x.EndDate).GreaterThanOrEqualTo(x => x.StartDate);
        RuleFor(x => x.TotalDays).GreaterThan(0);
        RuleFor(x => x.Notes).MaximumLength(1000).When(x => !string.IsNullOrWhiteSpace(x.Notes));
    }
}

public sealed class CreateLeaveRequestCommandHandler : ICommandHandler<CreateLeaveRequestCommand, LeaveRequestDto>
{
    private readonly IEmployeeRepository _employeeRepository;
    private readonly ILeaveBalanceRepository _leaveBalanceRepository;
    private readonly ILeaveRequestRepository _leaveRequestRepository;
    private readonly ILeaveTypeRepository _leaveTypeRepository;
    private readonly IUnitOfWork _unitOfWork;

    public CreateLeaveRequestCommandHandler(
        IEmployeeRepository employeeRepository,
        ILeaveBalanceRepository leaveBalanceRepository,
        ILeaveRequestRepository leaveRequestRepository,
        ILeaveTypeRepository leaveTypeRepository,
        IUnitOfWork unitOfWork)
    {
        _employeeRepository = employeeRepository;
        _leaveBalanceRepository = leaveBalanceRepository;
        _leaveRequestRepository = leaveRequestRepository;
        _leaveTypeRepository = leaveTypeRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<LeaveRequestDto> Handle(CreateLeaveRequestCommand request, CancellationToken cancellationToken)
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

        return await _unitOfWork.ExecuteInTransactionAsync(async ct =>
        {
            if (await _leaveRequestRepository.HasOverlappingRequestAsync(request.EmployeeId, request.StartDate, request.EndDate, ct))
            {
                throw new ConflictException("An overlapping leave request already exists for this employee.");
            }

            if (leaveType.RequiresBalance)
            {
                var balance = await _leaveBalanceRepository.GetByEmployeeTypeYearReadOnlyAsync(
                    request.EmployeeId,
                    request.LeaveTypeId,
                    request.StartDate.Year,
                    ct);

                if (balance is null)
                {
                    throw new ConflictException("Leave balance was not found for this employee, leave type, and year.");
                }

                var projectedAvailableBalance = balance.AvailableBalanceDays - request.TotalDays;
                var minimumAllowedBalance = leaveType.AllowNegativeBalance ? -leaveType.MaxNegativeBalanceDays : 0;
                if (projectedAvailableBalance < minimumAllowedBalance)
                {
                    throw new ConflictException("Leave balance is insufficient.");
                }
            }

            var leaveRequest = LeaveRequest.Create(
                request.EmployeeId,
                request.LeaveTypeId,
                request.StartDate,
                request.EndDate,
                request.TotalDays,
                request.Notes);

            await _leaveRequestRepository.AddAsync(leaveRequest, ct);
            await _unitOfWork.SaveChangesAsync(ct);

            return leaveRequest.ToDto();
        }, cancellationToken);
    }
}
