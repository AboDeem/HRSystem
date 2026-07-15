using FluentValidation;
using SMIT.HR.Application.Abstractions.Messaging;
using SMIT.HR.Application.Abstractions.Persistence;
using SMIT.HR.Application.Common.Exceptions;
using SMIT.HR.Application.Employees.Common;
using SMIT.HR.Application.Employees.Dtos;

namespace SMIT.HR.Application.Employees.Lifecycle.Queries.GetEmployeeLifecycleMetadata;

public sealed record GetEmployeeLifecycleMetadataQuery(Guid EmployeeId) : IQuery<EmployeeLifecycleMetadataDto>;

public sealed class GetEmployeeLifecycleMetadataQueryValidator
    : AbstractValidator<GetEmployeeLifecycleMetadataQuery>
{
    public GetEmployeeLifecycleMetadataQueryValidator()
    {
        RuleFor(x => x.EmployeeId).NotEmpty();
    }
}

public sealed class GetEmployeeLifecycleMetadataQueryHandler
    : IQueryHandler<GetEmployeeLifecycleMetadataQuery, EmployeeLifecycleMetadataDto>
{
    private readonly IEmployeeRepository _employeeRepository;
    private readonly IEmployeeLifecycleMetadataRepository _metadataRepository;

    public GetEmployeeLifecycleMetadataQueryHandler(
        IEmployeeRepository employeeRepository,
        IEmployeeLifecycleMetadataRepository metadataRepository)
    {
        _employeeRepository = employeeRepository;
        _metadataRepository = metadataRepository;
    }

    public async Task<EmployeeLifecycleMetadataDto> Handle(
        GetEmployeeLifecycleMetadataQuery request,
        CancellationToken cancellationToken)
    {
        if (await _employeeRepository.GetByIdReadOnlyAsync(request.EmployeeId, cancellationToken) is null)
        {
            throw new NotFoundException($"Employee '{request.EmployeeId}' was not found.");
        }

        var metadata = await _metadataRepository.GetByEmployeeIdReadOnlyAsync(request.EmployeeId, cancellationToken);
        if (metadata is null)
        {
            throw new NotFoundException($"Lifecycle metadata for employee '{request.EmployeeId}' was not found.");
        }

        return metadata.ToDto();
    }
}
