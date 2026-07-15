using FluentValidation;
using SMIT.HR.Application.Abstractions.Messaging;
using SMIT.HR.Application.Abstractions.Persistence;
using SMIT.HR.Application.Common.Exceptions;
using SMIT.HR.Application.Organization.Common;
using SMIT.HR.Application.Organization.Dtos;

namespace SMIT.HR.Application.Organization.Branches.Commands.UpdateBranch;

public sealed record UpdateBranchCommand(
    Guid BranchId,
    string Code,
    string NameEnglish,
    string NameArabic,
    string City,
    string? Address,
    bool IsActive) : ICommand<BranchDto>;

public sealed class UpdateBranchCommandValidator : AbstractValidator<UpdateBranchCommand>
{
    public UpdateBranchCommandValidator()
    {
        RuleFor(x => x.BranchId).NotEmpty();
        RuleFor(x => x.Code).NotEmpty().MaximumLength(20);
        RuleFor(x => x.NameEnglish).NotEmpty().MaximumLength(150);
        RuleFor(x => x.NameArabic).NotEmpty().MaximumLength(150);
        RuleFor(x => x.City).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Address).MaximumLength(300).When(x => !string.IsNullOrWhiteSpace(x.Address));
    }
}

public sealed class UpdateBranchCommandHandler : ICommandHandler<UpdateBranchCommand, BranchDto>
{
    private readonly IBranchRepository _branchRepository;
    private readonly IUnitOfWork _unitOfWork;

    public UpdateBranchCommandHandler(IBranchRepository branchRepository, IUnitOfWork unitOfWork)
    {
        _branchRepository = branchRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<BranchDto> Handle(UpdateBranchCommand request, CancellationToken cancellationToken)
    {
        var branch = await _branchRepository.GetByIdAsync(request.BranchId, cancellationToken);
        if (branch is null)
        {
            throw new NotFoundException($"Branch '{request.BranchId}' was not found.");
        }

        if (await _branchRepository.ExistsByCodeAsync(request.Code, request.BranchId, cancellationToken))
        {
            throw new ConflictException($"Branch code '{request.Code}' already exists.");
        }

        branch.UpdateDetails(request.Code, request.NameEnglish, request.NameArabic, request.City, request.Address);
        if (request.IsActive)
        {
            branch.Activate();
        }
        else
        {
            branch.Deactivate();
        }

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return branch.ToDto();
    }
}
