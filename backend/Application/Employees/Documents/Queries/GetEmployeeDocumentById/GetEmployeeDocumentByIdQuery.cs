using FluentValidation;
using SMIT.HR.Application.Abstractions.Messaging;
using SMIT.HR.Application.Abstractions.Persistence;
using SMIT.HR.Application.Common.Exceptions;
using SMIT.HR.Application.Employees.Common;
using SMIT.HR.Application.Employees.Dtos;

namespace SMIT.HR.Application.Employees.Documents.Queries.GetEmployeeDocumentById;

public sealed record GetEmployeeDocumentByIdQuery(Guid EmployeeId, Guid DocumentId) : IQuery<EmployeeDocumentDto>;

public sealed class GetEmployeeDocumentByIdQueryValidator : AbstractValidator<GetEmployeeDocumentByIdQuery>
{
    public GetEmployeeDocumentByIdQueryValidator()
    {
        RuleFor(x => x.EmployeeId).NotEmpty();
        RuleFor(x => x.DocumentId).NotEmpty();
    }
}

public sealed class GetEmployeeDocumentByIdQueryHandler
    : IQueryHandler<GetEmployeeDocumentByIdQuery, EmployeeDocumentDto>
{
    private readonly IEmployeeRepository _employeeRepository;
    private readonly IEmployeeDocumentRepository _documentRepository;

    public GetEmployeeDocumentByIdQueryHandler(
        IEmployeeRepository employeeRepository,
        IEmployeeDocumentRepository documentRepository)
    {
        _employeeRepository = employeeRepository;
        _documentRepository = documentRepository;
    }

    public async Task<EmployeeDocumentDto> Handle(
        GetEmployeeDocumentByIdQuery request,
        CancellationToken cancellationToken)
    {
        if (await _employeeRepository.GetByIdReadOnlyAsync(request.EmployeeId, cancellationToken) is null)
        {
            throw new NotFoundException($"Employee '{request.EmployeeId}' was not found.");
        }

        var document = await _documentRepository.GetByIdForEmployeeReadOnlyAsync(
            request.EmployeeId,
            request.DocumentId,
            cancellationToken);

        if (document is null)
        {
            throw new NotFoundException($"Employee document '{request.DocumentId}' was not found.");
        }

        return document.ToDto();
    }
}
