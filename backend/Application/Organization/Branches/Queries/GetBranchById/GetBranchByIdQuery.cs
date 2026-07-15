using FluentValidation;
using SMIT.HR.Application.Abstractions.Messaging;
using SMIT.HR.Application.Abstractions.Persistence;
using SMIT.HR.Application.Common.Exceptions;
using SMIT.HR.Application.Organization.Common;
using SMIT.HR.Application.Organization.Dtos;

namespace SMIT.HR.Application.Organization.Branches.Queries.GetBranchById;

public sealed record GetBranchByIdQuery(Guid BranchId) : IQuery<BranchDto>;

public sealed class GetBranchByIdQueryValidator : AbstractValidator<GetBranchByIdQuery>
{
    public GetBranchByIdQueryValidator()
    {
        RuleFor(x => x.BranchId).NotEmpty();
    }
}

public sealed class GetBranchByIdQueryHandler : IQueryHandler<GetBranchByIdQuery, BranchDto>
{
    private readonly IBranchRepository _branchRepository;

    public GetBranchByIdQueryHandler(IBranchRepository branchRepository)
    {
        _branchRepository = branchRepository;
    }

    public async Task<BranchDto> Handle(GetBranchByIdQuery request, CancellationToken cancellationToken)
    {
        var branch = await _branchRepository.GetByIdReadOnlyAsync(request.BranchId, cancellationToken);
        if (branch is null)
        {
            throw new NotFoundException($"Branch '{request.BranchId}' was not found.");
        }

        return branch.ToDto();
    }
}
