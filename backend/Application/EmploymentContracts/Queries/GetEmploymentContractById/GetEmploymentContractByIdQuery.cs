using FluentValidation;
using SMIT.HR.Application.Abstractions.Messaging;
using SMIT.HR.Application.Abstractions.Persistence;
using SMIT.HR.Application.Common.Exceptions;
using SMIT.HR.Application.EmploymentContracts.Common;
using SMIT.HR.Application.EmploymentContracts.Dtos;

namespace SMIT.HR.Application.EmploymentContracts.Queries.GetEmploymentContractById;

public sealed record GetEmploymentContractByIdQuery(Guid ContractId) : IQuery<EmploymentContractDto>;

public sealed class GetEmploymentContractByIdQueryValidator : AbstractValidator<GetEmploymentContractByIdQuery>
{
    public GetEmploymentContractByIdQueryValidator()
    {
        RuleFor(x => x.ContractId).NotEmpty();
    }
}

public sealed class GetEmploymentContractByIdQueryHandler
    : IQueryHandler<GetEmploymentContractByIdQuery, EmploymentContractDto>
{
    private readonly IEmploymentContractRepository _contractRepository;

    public GetEmploymentContractByIdQueryHandler(IEmploymentContractRepository contractRepository)
    {
        _contractRepository = contractRepository;
    }

    public async Task<EmploymentContractDto> Handle(
        GetEmploymentContractByIdQuery request,
        CancellationToken cancellationToken)
    {
        var contract = await _contractRepository.GetByIdReadOnlyAsync(request.ContractId, cancellationToken);
        if (contract is null)
        {
            throw new NotFoundException($"Employment contract '{request.ContractId}' was not found.");
        }

        return contract.ToDto();
    }
}
