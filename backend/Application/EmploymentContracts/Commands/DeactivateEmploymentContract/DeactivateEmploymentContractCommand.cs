using FluentValidation;
using SMIT.HR.Application.Abstractions.Messaging;
using SMIT.HR.Application.Abstractions.Persistence;
using SMIT.HR.Application.Common.Exceptions;

namespace SMIT.HR.Application.EmploymentContracts.Commands.DeactivateEmploymentContract;

public sealed record DeactivateEmploymentContractCommand(Guid ContractId) : ICommand<bool>;

public sealed class DeactivateEmploymentContractCommandValidator
    : AbstractValidator<DeactivateEmploymentContractCommand>
{
    public DeactivateEmploymentContractCommandValidator()
    {
        RuleFor(x => x.ContractId).NotEmpty();
    }
}

public sealed class DeactivateEmploymentContractCommandHandler
    : ICommandHandler<DeactivateEmploymentContractCommand, bool>
{
    private readonly IEmploymentContractRepository _contractRepository;
    private readonly IUnitOfWork _unitOfWork;

    public DeactivateEmploymentContractCommandHandler(
        IEmploymentContractRepository contractRepository,
        IUnitOfWork unitOfWork)
    {
        _contractRepository = contractRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<bool> Handle(
        DeactivateEmploymentContractCommand request,
        CancellationToken cancellationToken)
    {
        var contract = await _contractRepository.GetByIdAsync(request.ContractId, cancellationToken);
        if (contract is null)
        {
            throw new NotFoundException($"Employment contract '{request.ContractId}' was not found.");
        }

        contract.Deactivate();
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return true;
    }
}
