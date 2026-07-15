using FluentValidation;
using SMIT.HR.Application.Abstractions.Messaging;
using SMIT.HR.Application.Abstractions.Persistence;
using SMIT.HR.Application.Common.Exceptions;
using SMIT.HR.Application.Common.Models;
using SMIT.HR.Application.Payroll.Common;
using SMIT.HR.Application.Payroll.Dtos;

namespace SMIT.HR.Application.Payroll.BankExports.Queries.GetBankExportLines;

public sealed record GetBankExportLinesQuery(
    Guid BankExportBatchId,
    int PageNumber = 1,
    int PageSize = 20,
    Guid? EmployeeId = null) : IQuery<PagedResult<BankExportLineDto>>;

public sealed class GetBankExportLinesQueryValidator : AbstractValidator<GetBankExportLinesQuery>
{
    public GetBankExportLinesQueryValidator()
    {
        RuleFor(x => x.BankExportBatchId).NotEmpty();
        RuleFor(x => x.PageNumber).GreaterThan(0);
        RuleFor(x => x.PageSize).InclusiveBetween(1, 100);
        RuleFor(x => x.EmployeeId).NotEqual(Guid.Empty).When(x => x.EmployeeId.HasValue);
    }
}

public sealed class GetBankExportLinesQueryHandler
    : IQueryHandler<GetBankExportLinesQuery, PagedResult<BankExportLineDto>>
{
    private readonly IBankExportBatchRepository _bankExportBatchRepository;

    public GetBankExportLinesQueryHandler(IBankExportBatchRepository bankExportBatchRepository)
    {
        _bankExportBatchRepository = bankExportBatchRepository;
    }

    public async Task<PagedResult<BankExportLineDto>> Handle(
        GetBankExportLinesQuery request,
        CancellationToken cancellationToken)
    {
        if (!await _bankExportBatchRepository.ExistsByIdAsync(request.BankExportBatchId, cancellationToken))
        {
            throw new NotFoundException($"Bank export batch '{request.BankExportBatchId}' was not found.");
        }

        var result = await _bankExportBatchRepository.GetLinesAsync(
            request.BankExportBatchId,
            new BankExportLineFilter(request.PageNumber, request.PageSize, request.EmployeeId),
            cancellationToken);

        return result.ToDtoResult();
    }
}
