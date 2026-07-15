using FluentValidation;
using SMIT.HR.Application.Abstractions.Messaging;
using SMIT.HR.Application.Abstractions.Persistence;
using SMIT.HR.Application.Common.Exceptions;
using SMIT.HR.Application.Common.Models;
using SMIT.HR.Application.Payroll.Common;
using SMIT.HR.Application.Payroll.Dtos;

namespace SMIT.HR.Application.Payroll.Wps.Queries.GetWpsFileLines;

public sealed record GetWpsFileLinesQuery(
    Guid WpsFileId,
    int PageNumber = 1,
    int PageSize = 20,
    Guid? EmployeeId = null) : IQuery<PagedResult<WpsFileLineDto>>;

public sealed class GetWpsFileLinesQueryValidator : AbstractValidator<GetWpsFileLinesQuery>
{
    public GetWpsFileLinesQueryValidator()
    {
        RuleFor(x => x.WpsFileId).NotEmpty();
        RuleFor(x => x.PageNumber).GreaterThan(0);
        RuleFor(x => x.PageSize).InclusiveBetween(1, 100);
        RuleFor(x => x.EmployeeId).NotEqual(Guid.Empty).When(x => x.EmployeeId.HasValue);
    }
}

public sealed class GetWpsFileLinesQueryHandler
    : IQueryHandler<GetWpsFileLinesQuery, PagedResult<WpsFileLineDto>>
{
    private readonly IWpsFileRepository _wpsFileRepository;

    public GetWpsFileLinesQueryHandler(IWpsFileRepository wpsFileRepository)
    {
        _wpsFileRepository = wpsFileRepository;
    }

    public async Task<PagedResult<WpsFileLineDto>> Handle(
        GetWpsFileLinesQuery request,
        CancellationToken cancellationToken)
    {
        if (!await _wpsFileRepository.ExistsByIdAsync(request.WpsFileId, cancellationToken))
        {
            throw new NotFoundException($"WPS file '{request.WpsFileId}' was not found.");
        }

        var result = await _wpsFileRepository.GetLinesAsync(
            request.WpsFileId,
            new WpsFileLineFilter(request.PageNumber, request.PageSize, request.EmployeeId),
            cancellationToken);

        return result.ToDtoResult();
    }
}
