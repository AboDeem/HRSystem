using FluentValidation;
using SMIT.HR.Application.Abstractions.Messaging;
using SMIT.HR.Application.Abstractions.Persistence;
using SMIT.HR.Application.Common.Exceptions;

namespace SMIT.HR.Application.Organization.Branches.Commands.DeactivateBranch;

public sealed record DeactivateBranchCommand(Guid BranchId) : ICommand<bool>;

public sealed class DeactivateBranchCommandValidator : AbstractValidator<DeactivateBranchCommand>
{
    public DeactivateBranchCommandValidator()
    {
        RuleFor(x => x.BranchId).NotEmpty();
    }
}

public sealed class DeactivateBranchCommandHandler : ICommandHandler<DeactivateBranchCommand, bool>
{
    private readonly IBranchRepository _branchRepository;
    private readonly IUnitOfWork _unitOfWork;

    public DeactivateBranchCommandHandler(IBranchRepository branchRepository, IUnitOfWork unitOfWork)
    {
        _branchRepository = branchRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<bool> Handle(DeactivateBranchCommand request, CancellationToken cancellationToken)
    {
        var branch = await _branchRepository.GetByIdAsync(request.BranchId, cancellationToken);
        if (branch is null)
        {
            throw new NotFoundException($"Branch '{request.BranchId}' was not found.");
        }

        branch.Deactivate();
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return true;
    }
}
