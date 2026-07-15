using FluentValidation;
using SMIT.HR.Application.Abstractions.Messaging;
using SMIT.HR.Application.Abstractions.Persistence;
using SMIT.HR.Application.Common.Exceptions;
using SMIT.HR.Application.Payroll.Common;
using SMIT.HR.Application.Payroll.Dtos;
using SMIT.HR.Domain.Payroll.Enums;

namespace SMIT.HR.Application.Payroll.Wps.Commands.MarkWpsFileDownloaded;

public sealed record MarkWpsFileDownloadedCommand(Guid WpsFileId) : ICommand<WpsFileDto>;

public sealed class MarkWpsFileDownloadedCommandValidator : AbstractValidator<MarkWpsFileDownloadedCommand>
{
    public MarkWpsFileDownloadedCommandValidator()
    {
        RuleFor(x => x.WpsFileId).NotEmpty();
    }
}

public sealed class MarkWpsFileDownloadedCommandHandler
    : ICommandHandler<MarkWpsFileDownloadedCommand, WpsFileDto>
{
    private readonly IWpsFileRepository _wpsFileRepository;
    private readonly IUnitOfWork _unitOfWork;

    public MarkWpsFileDownloadedCommandHandler(
        IWpsFileRepository wpsFileRepository,
        IUnitOfWork unitOfWork)
    {
        _wpsFileRepository = wpsFileRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<WpsFileDto> Handle(
        MarkWpsFileDownloadedCommand request,
        CancellationToken cancellationToken)
    {
        var wpsFile = await _wpsFileRepository.GetByIdAsync(request.WpsFileId, cancellationToken);
        if (wpsFile is null)
        {
            throw new NotFoundException($"WPS file '{request.WpsFileId}' was not found.");
        }

        if (wpsFile.Status == WpsFileStatus.Downloaded)
        {
            return wpsFile.ToDto();
        }

        if (wpsFile.Status != WpsFileStatus.Generated)
        {
            throw new ConflictException("Only generated WPS files can be marked as downloaded.");
        }

        wpsFile.MarkDownloaded();
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return wpsFile.ToDto();
    }
}
