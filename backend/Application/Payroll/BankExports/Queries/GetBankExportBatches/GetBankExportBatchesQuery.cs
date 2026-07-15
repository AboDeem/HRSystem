using FluentValidation;
using SMIT.HR.Application.Abstractions.Messaging;
using SMIT.HR.Application.Abstractions.Persistence;
using SMIT.HR.Application.Common.Models;
using SMIT.HR.Application.Payroll.Common;
using SMIT.HR.Application.Payroll.Dtos;
using SMIT.HR.Domain.Payroll.Enums;

namespace SMIT.HR.Application.Payroll.BankExports.Queries.GetBankExportBatches;

public sealed record GetBankExportBatchesQuery(
    int PageNumber = 1,
    int PageSize = 20,
    Guid? PayrollRunId = null,
    Guid? WpsFileId = null,
    BankExportBatchStatus? Status = null,
    bool IncludeInactive = false) : IQuery<PagedResult<BankExportBatchDto>>;

public sealed class GetBankExportBatchesQueryValidator : AbstractValidator<GetBankExportBatchesQuery>
{
    public GetBankExportBatchesQueryValidator()
    {
        RuleFor(x => x.PageNumber).GreaterThan(0);
        RuleFor(x => x.PageSize).InclusiveBetween(1, 100);
        RuleFor(x => x.PayrollRunId).NotEqual(Guid.Empty).When(x => x.PayrollRunId.HasValue);
        RuleFor(x => x.WpsFileId).NotEqual(Guid.Empty).When(x => x.WpsFileId.HasValue);
        RuleFor(x => x.Status).IsInEnum().When(x => x.Status.HasValue);
    }
}

public sealed class GetBankExportBatchesQueryHandler
    : IQueryHandler<GetBankExportBatchesQuery, PagedResult<BankExportBatchDto>>
{
    private readonly IBankExportBatchRepository _bankExportBatchRepository;

    public GetBankExportBatchesQueryHandler(IBankExportBatchRepository bankExportBatchRepository)
    {
        _bankExportBatchRepository = bankExportBatchRepository;
    }

    public async Task<PagedResult<BankExportBatchDto>> Handle(
        GetBankExportBatchesQuery request,
        CancellationToken cancellationToken)
    {
        var result = await _bankExportBatchRepository.GetPagedAsync(
            new BankExportBatchFilter(
                request.PageNumber,
                request.PageSize,
                request.PayrollRunId,
                request.WpsFileId,
                request.Status,
                request.IncludeInactive),
            cancellationToken);

        return result.ToDtoResult();
    }
}
