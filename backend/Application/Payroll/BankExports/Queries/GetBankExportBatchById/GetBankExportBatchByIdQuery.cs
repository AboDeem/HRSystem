using FluentValidation;
using SMIT.HR.Application.Abstractions.Messaging;
using SMIT.HR.Application.Abstractions.Persistence;
using SMIT.HR.Application.Common.Exceptions;
using SMIT.HR.Application.Payroll.Common;
using SMIT.HR.Application.Payroll.Dtos;

namespace SMIT.HR.Application.Payroll.BankExports.Queries.GetBankExportBatchById;

public sealed record GetBankExportBatchByIdQuery(Guid BankExportBatchId) : IQuery<BankExportBatchDto>;

public sealed class GetBankExportBatchByIdQueryValidator : AbstractValidator<GetBankExportBatchByIdQuery>
{
    public GetBankExportBatchByIdQueryValidator()
    {
        RuleFor(x => x.BankExportBatchId).NotEmpty();
    }
}

public sealed class GetBankExportBatchByIdQueryHandler
    : IQueryHandler<GetBankExportBatchByIdQuery, BankExportBatchDto>
{
    private readonly IBankExportBatchRepository _bankExportBatchRepository;

    public GetBankExportBatchByIdQueryHandler(IBankExportBatchRepository bankExportBatchRepository)
    {
        _bankExportBatchRepository = bankExportBatchRepository;
    }

    public async Task<BankExportBatchDto> Handle(
        GetBankExportBatchByIdQuery request,
        CancellationToken cancellationToken)
    {
        var batch = await _bankExportBatchRepository.GetByIdReadOnlyAsync(
            request.BankExportBatchId,
            cancellationToken);

        if (batch is null)
        {
            throw new NotFoundException($"Bank export batch '{request.BankExportBatchId}' was not found.");
        }

        return batch.ToDto();
    }
}
