using FluentValidation;
using SMIT.HR.Application.Abstractions.Messaging;
using SMIT.HR.Application.Abstractions.Persistence;
using SMIT.HR.Application.Common.Exceptions;
using SMIT.HR.Application.Payroll.Common;
using SMIT.HR.Application.Payroll.Dtos;
using SMIT.HR.Domain.Payroll.PayrollRuns;

namespace SMIT.HR.Application.Payroll.PayrollPeriods.Commands.CreatePayrollPeriod;

public sealed record CreatePayrollPeriodCommand(
    string Code,
    string Name,
    DateOnly StartDate,
    DateOnly EndDate) : ICommand<PayrollPeriodDto>;

public sealed class CreatePayrollPeriodCommandValidator : AbstractValidator<CreatePayrollPeriodCommand>
{
    public CreatePayrollPeriodCommandValidator()
    {
        RuleFor(x => x.Code).NotEmpty().MaximumLength(30);
        RuleFor(x => x.Name).NotEmpty().MaximumLength(150);
        RuleFor(x => x.EndDate).GreaterThanOrEqualTo(x => x.StartDate);
    }
}

public sealed class CreatePayrollPeriodCommandHandler
    : ICommandHandler<CreatePayrollPeriodCommand, PayrollPeriodDto>
{
    private readonly IPayrollPeriodRepository _periodRepository;
    private readonly IUnitOfWork _unitOfWork;

    public CreatePayrollPeriodCommandHandler(IPayrollPeriodRepository periodRepository, IUnitOfWork unitOfWork)
    {
        _periodRepository = periodRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<PayrollPeriodDto> Handle(CreatePayrollPeriodCommand request, CancellationToken cancellationToken)
    {
        if (await _periodRepository.ExistsByCodeAsync(request.Code, null, cancellationToken))
        {
            throw new ConflictException($"Payroll period code '{request.Code}' already exists.");
        }

        var period = PayrollPeriod.Create(request.Code, request.Name, request.StartDate, request.EndDate);

        await _periodRepository.AddAsync(period, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return period.ToDto();
    }
}
