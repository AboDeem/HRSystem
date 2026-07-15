using FluentValidation;
using SMIT.HR.Application.Abstractions.Messaging;
using SMIT.HR.Application.Abstractions.Persistence;
using SMIT.HR.Application.Common.Exceptions;
using SMIT.HR.Application.Employees.Common;
using SMIT.HR.Application.Employees.Dtos;
using SMIT.HR.Domain.Employees.Documents;

namespace SMIT.HR.Application.Employees.Documents.Commands.CreateEmployeeDocument;

public sealed record CreateEmployeeDocumentCommand(
    Guid EmployeeId,
    EmployeeDocumentType DocumentType,
    string ReferenceNumber,
    DateOnly? IssueDate,
    DateOnly? ExpiryDate,
    string? IssuingAuthority,
    string? Notes,
    string? FileName,
    string? FilePath,
    string? StorageReference) : ICommand<EmployeeDocumentDto>;

public sealed class CreateEmployeeDocumentCommandValidator : AbstractValidator<CreateEmployeeDocumentCommand>
{
    public CreateEmployeeDocumentCommandValidator()
    {
        RuleFor(x => x.EmployeeId).NotEmpty();
        RuleFor(x => x.DocumentType).IsInEnum();
        RuleFor(x => x.ReferenceNumber).NotEmpty().MaximumLength(80);
        RuleFor(x => x.IssuingAuthority).MaximumLength(200).When(x => !string.IsNullOrWhiteSpace(x.IssuingAuthority));
        RuleFor(x => x.Notes).MaximumLength(1000).When(x => !string.IsNullOrWhiteSpace(x.Notes));
        RuleFor(x => x.FileName).MaximumLength(260).When(x => !string.IsNullOrWhiteSpace(x.FileName));
        RuleFor(x => x.FilePath).MaximumLength(500).When(x => !string.IsNullOrWhiteSpace(x.FilePath));
        RuleFor(x => x.StorageReference).MaximumLength(200).When(x => !string.IsNullOrWhiteSpace(x.StorageReference));
        RuleFor(x => x)
            .Must(x => !x.IssueDate.HasValue || !x.ExpiryDate.HasValue || x.ExpiryDate.Value >= x.IssueDate.Value)
            .WithMessage("Expiry date cannot be earlier than issue date.");
    }
}

public sealed class CreateEmployeeDocumentCommandHandler
    : ICommandHandler<CreateEmployeeDocumentCommand, EmployeeDocumentDto>
{
    private readonly IEmployeeRepository _employeeRepository;
    private readonly IEmployeeDocumentRepository _documentRepository;
    private readonly IUnitOfWork _unitOfWork;

    public CreateEmployeeDocumentCommandHandler(
        IEmployeeRepository employeeRepository,
        IEmployeeDocumentRepository documentRepository,
        IUnitOfWork unitOfWork)
    {
        _employeeRepository = employeeRepository;
        _documentRepository = documentRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<EmployeeDocumentDto> Handle(
        CreateEmployeeDocumentCommand request,
        CancellationToken cancellationToken)
    {
        if (await _employeeRepository.GetByIdReadOnlyAsync(request.EmployeeId, cancellationToken) is null)
        {
            throw new NotFoundException($"Employee '{request.EmployeeId}' was not found.");
        }

        var document = EmployeeDocument.Create(
            request.EmployeeId,
            request.DocumentType,
            request.ReferenceNumber,
            request.IssueDate,
            request.ExpiryDate,
            request.IssuingAuthority,
            request.Notes,
            request.FileName,
            request.FilePath,
            request.StorageReference);

        await _documentRepository.AddAsync(document, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return document.ToDto();
    }
}
