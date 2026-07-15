using FluentValidation;
using SMIT.HR.Application.Abstractions.Messaging;
using SMIT.HR.Application.Abstractions.Persistence;
using SMIT.HR.Application.Common.Exceptions;
using SMIT.HR.Application.Payroll.Common;
using SMIT.HR.Application.Payroll.Dtos;

namespace SMIT.HR.Application.Payroll.EmployeeSalaryPackages.Queries.GetEmployeeSalaryPackageById;

public sealed record GetEmployeeSalaryPackageByIdQuery(Guid PackageId) : IQuery<EmployeeSalaryPackageDto>;

public sealed class GetEmployeeSalaryPackageByIdQueryValidator
    : AbstractValidator<GetEmployeeSalaryPackageByIdQuery>
{
    public GetEmployeeSalaryPackageByIdQueryValidator()
    {
        RuleFor(x => x.PackageId).NotEmpty();
    }
}

public sealed class GetEmployeeSalaryPackageByIdQueryHandler
    : IQueryHandler<GetEmployeeSalaryPackageByIdQuery, EmployeeSalaryPackageDto>
{
    private readonly IEmployeeSalaryPackageRepository _packageRepository;

    public GetEmployeeSalaryPackageByIdQueryHandler(IEmployeeSalaryPackageRepository packageRepository)
    {
        _packageRepository = packageRepository;
    }

    public async Task<EmployeeSalaryPackageDto> Handle(
        GetEmployeeSalaryPackageByIdQuery request,
        CancellationToken cancellationToken)
    {
        var package = await _packageRepository.GetByIdReadOnlyAsync(request.PackageId, cancellationToken);
        if (package is null)
        {
            throw new NotFoundException($"Employee salary package '{request.PackageId}' was not found.");
        }

        return package.ToDto();
    }
}
