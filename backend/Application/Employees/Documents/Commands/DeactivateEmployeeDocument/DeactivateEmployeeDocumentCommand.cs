using FluentValidation;
using SMIT.HR.Application.Abstractions.Messaging;
using SMIT.HR.Application.Abstractions.Persistence;
using SMIT.HR.Application.Common.Exceptions;

namespace SMIT.HR.Application.Employees.Documents.Commands.DeactivateEmployeeDocument;

public sealed record DeactivateEmployeeDocumentCommand(Guid EmployeeId, Guid DocumentId) : ICommand<Unit>;

public readonly record struct Unit;

public sealed class DeactivateEmployeeDocumentCommandValidator : AbstractValidator<DeactivateEmployeeDocumentCommand>
{
    public DeactivateEmployeeDocumentCommandValidator()
    {
        RuleFor(x => x.EmployeeId).NotEmpty();
        RuleFor(x => x.DocumentId).NotEmpty();
    }
}

public sealed class DeactivateEmployeeDocumentCommandHandler
    : ICommandHandler<DeactivateEmployeeDocumentCommand, Unit>
{
    private readonly IEmployeeRepository _employeeRepository;
    private readonly IEmployeeDocumentRepository _documentRepository;
    private readonly IUnitOfWork _unitOfWork;

    public DeactivateEmployeeDocumentCommandHandler(
        IEmployeeRepository employeeRepository,
        IEmployeeDocumentRepository documentRepository,
        IUnitOfWork unitOfWork)
    {
        _employeeRepository = employeeRepository;
        _documentRepository = documentRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Unit> Handle(
        DeactivateEmployeeDocumentCommand request,
        CancellationToken cancellationToken)
    {
        if (await _employeeRepository.GetByIdReadOnlyAsync(request.EmployeeId, cancellationToken) is null)
        {
            throw new NotFoundException($"Employee '{request.EmployeeId}' was not found.");
        }

        var document = await _documentRepository.GetByIdForEmployeeAsync(
            request.EmployeeId,
            request.DocumentId,
            cancellationToken);

        if (document is null)
        {
            throw new NotFoundException($"Employee document '{request.DocumentId}' was not found.");
        }

        document.Deactivate();
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return new Unit();
    }
}
