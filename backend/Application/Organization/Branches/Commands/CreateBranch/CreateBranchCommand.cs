using FluentValidation;
using SMIT.HR.Application.Abstractions.Messaging;
using SMIT.HR.Application.Abstractions.Persistence;
using SMIT.HR.Application.Common.Exceptions;
using SMIT.HR.Application.Organization.Common;
using SMIT.HR.Application.Organization.Dtos;
using SMIT.HR.Domain.Organization;

namespace SMIT.HR.Application.Organization.Branches.Commands.CreateBranch;

public sealed record CreateBranchCommand(
    string Code,
    string NameEnglish,
    string NameArabic,
    string City,
    string? Address) : ICommand<BranchDto>;

public sealed class CreateBranchCommandValidator : AbstractValidator<CreateBranchCommand>
{
    public CreateBranchCommandValidator()
    {
        RuleFor(x => x.Code).NotEmpty().MaximumLength(20);
        RuleFor(x => x.NameEnglish).NotEmpty().MaximumLength(150);
        RuleFor(x => x.NameArabic).NotEmpty().MaximumLength(150);
        RuleFor(x => x.City).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Address).MaximumLength(300).When(x => !string.IsNullOrWhiteSpace(x.Address));
    }
}

public sealed class CreateBranchCommandHandler : ICommandHandler<CreateBranchCommand, BranchDto>
{
    private readonly IBranchRepository _branchRepository;
    private readonly IUnitOfWork _unitOfWork;

    public CreateBranchCommandHandler(IBranchRepository branchRepository, IUnitOfWork unitOfWork)
    {
        _branchRepository = branchRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<BranchDto> Handle(CreateBranchCommand request, CancellationToken cancellationToken)
    {
        if (await _branchRepository.ExistsByCodeAsync(request.Code, null, cancellationToken))
        {
            throw new ConflictException($"Branch code '{request.Code}' already exists.");
        }

        var branch = Branch.Create(
            request.Code,
            request.NameEnglish,
            request.NameArabic,
            request.City,
            request.Address);

        await _branchRepository.AddAsync(branch, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return branch.ToDto();
    }
}
