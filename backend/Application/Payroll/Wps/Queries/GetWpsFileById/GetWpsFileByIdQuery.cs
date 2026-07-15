using FluentValidation;
using SMIT.HR.Application.Abstractions.Messaging;
using SMIT.HR.Application.Abstractions.Persistence;
using SMIT.HR.Application.Common.Exceptions;
using SMIT.HR.Application.Payroll.Common;
using SMIT.HR.Application.Payroll.Dtos;

namespace SMIT.HR.Application.Payroll.Wps.Queries.GetWpsFileById;

public sealed record GetWpsFileByIdQuery(Guid WpsFileId) : IQuery<WpsFileDto>;

public sealed class GetWpsFileByIdQueryValidator : AbstractValidator<GetWpsFileByIdQuery>
{
    public GetWpsFileByIdQueryValidator()
    {
        RuleFor(x => x.WpsFileId).NotEmpty();
    }
}

public sealed class GetWpsFileByIdQueryHandler : IQueryHandler<GetWpsFileByIdQuery, WpsFileDto>
{
    private readonly IWpsFileRepository _wpsFileRepository;

    public GetWpsFileByIdQueryHandler(IWpsFileRepository wpsFileRepository)
    {
        _wpsFileRepository = wpsFileRepository;
    }

    public async Task<WpsFileDto> Handle(GetWpsFileByIdQuery request, CancellationToken cancellationToken)
    {
        var wpsFile = await _wpsFileRepository.GetByIdReadOnlyAsync(request.WpsFileId, cancellationToken);
        if (wpsFile is null)
        {
            throw new NotFoundException($"WPS file '{request.WpsFileId}' was not found.");
        }

        return wpsFile.ToDto();
    }
}
