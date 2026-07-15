using FluentValidation;
using SMIT.HR.Application.Abstractions.Messaging;
using SMIT.HR.Application.Abstractions.Persistence;
using SMIT.HR.Application.Common.Exceptions;
using SMIT.HR.Application.Payroll.Common;
using SMIT.HR.Application.Payroll.Dtos;
using SMIT.HR.Domain.Payroll.Enums;

namespace SMIT.HR.Application.Payroll.BankExports.Commands.MarkBankExportBatchDownloaded;

public sealed record MarkBankExportBatchDownloadedCommand(Guid BankExportBatchId) : ICommand<BankExportBatchDto>;

public sealed class MarkBankExportBatchDownloadedCommandValidator
    : AbstractValidator<MarkBankExportBatchDownloadedCommand>
{
    public MarkBankExportBatchDownloadedCommandValidator()
    {
        RuleFor(x => x.BankExportBatchId).NotEmpty();
    }
}

public sealed class MarkBankExportBatchDownloadedCommandHandler
    : ICommandHandler<MarkBankExportBatchDownloadedCommand, BankExportBatchDto>
{
    private readonly IBankExportBatchRepository _bankExportBatchRepository;
    private readonly IUnitOfWork _unitOfWork;

    public MarkBankExportBatchDownloadedCommandHandler(
        IBankExportBatchRepository bankExportBatchRepository,
        IUnitOfWork unitOfWork)
    {
        _bankExportBatchRepository = bankExportBatchRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<BankExportBatchDto> Handle(
        MarkBankExportBatchDownloadedCommand request,
        CancellationToken cancellationToken)
    {
        var batch = await _bankExportBatchRepository.GetByIdAsync(request.BankExportBatchId, cancellationToken);
        if (batch is null)
        {
            throw new NotFoundException($"Bank export batch '{request.BankExportBatchId}' was not found.");
        }

        if (batch.Status == BankExportBatchStatus.Downloaded)
        {
            return batch.ToDto();
        }

        if (batch.Status != BankExportBatchStatus.Generated)
        {
            throw new ConflictException("Only generated bank export batches can be marked as downloaded.");
        }

        batch.MarkDownloaded();
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return batch.ToDto();
    }
}
