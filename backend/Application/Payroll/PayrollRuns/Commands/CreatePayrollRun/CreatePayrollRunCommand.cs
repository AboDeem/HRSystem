using FluentValidation;
using SMIT.HR.Application.Abstractions.Messaging;
using SMIT.HR.Application.Abstractions.Persistence;
using SMIT.HR.Application.Common.Exceptions;
using SMIT.HR.Application.Payroll.Common;
using SMIT.HR.Application.Payroll.Dtos;
using SMIT.HR.Domain.Payroll.Enums;
using SMIT.HR.Domain.Payroll.PayrollRuns;

namespace SMIT.HR.Application.Payroll.PayrollRuns.Commands.CreatePayrollRun;

public sealed record CreatePayrollRunCommand(
    Guid PayrollPeriodId,
    Guid? PayrollGroupId,
    string? Notes) : ICommand<PayrollRunDto>;

public sealed class CreatePayrollRunCommandValidator : AbstractValidator<CreatePayrollRunCommand>
{
    public CreatePayrollRunCommandValidator()
    {
        RuleFor(x => x.PayrollPeriodId).NotEmpty();
        RuleFor(x => x.Notes).MaximumLength(1000).When(x => !string.IsNullOrWhiteSpace(x.Notes));
    }
}

public sealed class CreatePayrollRunCommandHandler : ICommandHandler<CreatePayrollRunCommand, PayrollRunDto>
{
    private readonly IPayrollGroupRepository _groupRepository;
    private readonly IPayrollPeriodRepository _periodRepository;
    private readonly IPayrollRunRepository _runRepository;
    private readonly IUnitOfWork _unitOfWork;

    public CreatePayrollRunCommandHandler(
        IPayrollGroupRepository groupRepository,
        IPayrollPeriodRepository periodRepository,
        IPayrollRunRepository runRepository,
        IUnitOfWork unitOfWork)
    {
        _groupRepository = groupRepository;
        _periodRepository = periodRepository;
        _runRepository = runRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<PayrollRunDto> Handle(CreatePayrollRunCommand request, CancellationToken cancellationToken)
    {
        var period = await _periodRepository.GetByIdReadOnlyAsync(request.PayrollPeriodId, cancellationToken);
        if (period is null)
        {
            throw new NotFoundException($"Payroll period '{request.PayrollPeriodId}' was not found.");
        }

        if (period.Status == PayrollPeriodStatus.Closed)
        {
            throw new ConflictException("Payroll runs cannot be created for a closed payroll period.");
        }

        if (request.PayrollGroupId.HasValue)
        {
            var group = await _groupRepository.GetByIdReadOnlyAsync(request.PayrollGroupId.Value, cancellationToken);
            if (group is null)
            {
                throw new NotFoundException($"Payroll group '{request.PayrollGroupId.Value}' was not found.");
            }

            if (!group.IsActive)
            {
                throw new ConflictException("Payroll runs require an active payroll group.");
            }
        }

        if (await _runRepository.ExistsForPeriodGroupAsync(
                request.PayrollPeriodId,
                request.PayrollGroupId,
                null,
                cancellationToken))
        {
            throw new ConflictException("A payroll run already exists for this period and payroll group scope.");
        }

        var run = PayrollRun.Create(request.PayrollPeriodId, request.PayrollGroupId, request.Notes);

        await _runRepository.AddAsync(run, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return run.ToDto();
    }
}
