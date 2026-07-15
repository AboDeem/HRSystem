using FluentValidation;
using SMIT.HR.Application.Abstractions.Messaging;
using SMIT.HR.Application.Abstractions.Persistence;
using SMIT.HR.Application.Common.Exceptions;
using SMIT.HR.Application.Employees.Common;
using SMIT.HR.Application.Employees.Dtos;

namespace SMIT.HR.Application.Employees.Queries.GetEmployeeById;

public sealed record GetEmployeeByIdQuery(Guid EmployeeId) : IQuery<EmployeeDto>;

public sealed class GetEmployeeByIdQueryValidator : AbstractValidator<GetEmployeeByIdQuery>
{
    public GetEmployeeByIdQueryValidator()
    {
        RuleFor(x => x.EmployeeId).NotEmpty();
    }
}

public sealed class GetEmployeeByIdQueryHandler : IQueryHandler<GetEmployeeByIdQuery, EmployeeDto>
{
    private readonly IEmployeeRepository _employeeRepository;

    public GetEmployeeByIdQueryHandler(IEmployeeRepository employeeRepository)
    {
        _employeeRepository = employeeRepository;
    }

    public async Task<EmployeeDto> Handle(GetEmployeeByIdQuery request, CancellationToken cancellationToken)
    {
        var employee = await _employeeRepository.GetByIdReadOnlyAsync(request.EmployeeId, cancellationToken);
        if (employee is null)
        {
            throw new NotFoundException($"Employee '{request.EmployeeId}' was not found.");
        }

        return employee.ToDto();
    }
}
