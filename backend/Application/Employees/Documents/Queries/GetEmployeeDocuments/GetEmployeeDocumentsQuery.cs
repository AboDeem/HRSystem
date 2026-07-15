using FluentValidation;
using SMIT.HR.Application.Abstractions.Messaging;
using SMIT.HR.Application.Abstractions.Persistence;
using SMIT.HR.Application.Common.Exceptions;
using SMIT.HR.Application.Common.Models;
using SMIT.HR.Application.Employees.Common;
using SMIT.HR.Application.Employees.Dtos;
using SMIT.HR.Domain.Employees.Documents;

namespace SMIT.HR.Application.Employees.Documents.Queries.GetEmployeeDocuments;

public sealed record GetEmployeeDocumentsQuery(
    Guid EmployeeId,
    int PageNumber = 1,
    int PageSize = 20,
    string? Search = null,
    EmployeeDocumentType? DocumentType = null,
    DateOnly? ExpiringBefore = null,
    bool IncludeInactive = false) : IQuery<PagedResult<EmployeeDocumentDto>>;

public sealed class GetEmployeeDocumentsQueryValidator : AbstractValidator<GetEmployeeDocumentsQuery>
{
    public GetEmployeeDocumentsQueryValidator()
    {
        RuleFor(x => x.EmployeeId).NotEmpty();
        RuleFor(x => x.PageNumber).GreaterThan(0);
        RuleFor(x => x.PageSize).InclusiveBetween(1, 100);
        RuleFor(x => x.Search).MaximumLength(100).When(x => !string.IsNullOrWhiteSpace(x.Search));
        RuleFor(x => x.DocumentType).IsInEnum().When(x => x.DocumentType.HasValue);
    }
}

public sealed class GetEmployeeDocumentsQueryHandler
    : IQueryHandler<GetEmployeeDocumentsQuery, PagedResult<EmployeeDocumentDto>>
{
    private readonly IEmployeeRepository _employeeRepository;
    private readonly IEmployeeDocumentRepository _documentRepository;

    public GetEmployeeDocumentsQueryHandler(
        IEmployeeRepository employeeRepository,
        IEmployeeDocumentRepository documentRepository)
    {
        _employeeRepository = employeeRepository;
        _documentRepository = documentRepository;
    }

    public async Task<PagedResult<EmployeeDocumentDto>> Handle(
        GetEmployeeDocumentsQuery request,
        CancellationToken cancellationToken)
    {
        if (await _employeeRepository.GetByIdReadOnlyAsync(request.EmployeeId, cancellationToken) is null)
        {
            throw new NotFoundException($"Employee '{request.EmployeeId}' was not found.");
        }

        var filter = new EmployeeDocumentFilter(
            request.PageNumber,
            request.PageSize,
            request.EmployeeId,
            request.Search,
            request.DocumentType,
            request.ExpiringBefore,
            request.IncludeInactive);

        var documents = await _documentRepository.GetPagedAsync(filter, cancellationToken);
        return documents.ToDtoResult();
    }
}
