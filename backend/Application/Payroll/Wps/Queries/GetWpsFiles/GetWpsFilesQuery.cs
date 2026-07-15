using FluentValidation;
using SMIT.HR.Application.Abstractions.Messaging;
using SMIT.HR.Application.Abstractions.Persistence;
using SMIT.HR.Application.Common.Models;
using SMIT.HR.Application.Payroll.Common;
using SMIT.HR.Application.Payroll.Dtos;
using SMIT.HR.Domain.Payroll.Enums;

namespace SMIT.HR.Application.Payroll.Wps.Queries.GetWpsFiles;

public sealed record GetWpsFilesQuery(
    int PageNumber = 1,
    int PageSize = 20,
    Guid? PayrollRunId = null,
    WpsFileStatus? Status = null,
    bool IncludeInactive = false) : IQuery<PagedResult<WpsFileDto>>;

public sealed class GetWpsFilesQueryValidator : AbstractValidator<GetWpsFilesQuery>
{
    public GetWpsFilesQueryValidator()
    {
        RuleFor(x => x.PageNumber).GreaterThan(0);
        RuleFor(x => x.PageSize).InclusiveBetween(1, 100);
        RuleFor(x => x.PayrollRunId).NotEqual(Guid.Empty).When(x => x.PayrollRunId.HasValue);
        RuleFor(x => x.Status).IsInEnum().When(x => x.Status.HasValue);
    }
}

public sealed class GetWpsFilesQueryHandler : IQueryHandler<GetWpsFilesQuery, PagedResult<WpsFileDto>>
{
    private readonly IWpsFileRepository _wpsFileRepository;

    public GetWpsFilesQueryHandler(IWpsFileRepository wpsFileRepository)
    {
        _wpsFileRepository = wpsFileRepository;
    }

    public async Task<PagedResult<WpsFileDto>> Handle(
        GetWpsFilesQuery request,
        CancellationToken cancellationToken)
    {
        var result = await _wpsFileRepository.GetPagedAsync(
            new WpsFileFilter(
                request.PageNumber,
                request.PageSize,
                request.PayrollRunId,
                request.Status,
                request.IncludeInactive),
            cancellationToken);

        return result.ToDtoResult();
    }
}
