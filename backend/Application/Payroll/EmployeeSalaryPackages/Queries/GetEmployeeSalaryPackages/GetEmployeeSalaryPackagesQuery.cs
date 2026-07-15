using FluentValidation;
using SMIT.HR.Application.Abstractions.Messaging;
using SMIT.HR.Application.Abstractions.Persistence;
using SMIT.HR.Application.Common.Models;
using SMIT.HR.Application.Payroll.Common;
using SMIT.HR.Application.Payroll.Dtos;

namespace SMIT.HR.Application.Payroll.EmployeeSalaryPackages.Queries.GetEmployeeSalaryPackages;

public sealed record GetEmployeeSalaryPackagesQuery(
    int PageNumber = 1,
    int PageSize = 20,
    Guid? EmployeeId = null,
    Guid? PayrollGroupId = null,
    bool IncludeInactive = false) : IQuery<PagedResult<EmployeeSalaryPackageDto>>;

public sealed class GetEmployeeSalaryPackagesQueryValidator
    : AbstractValidator<GetEmployeeSalaryPackagesQuery>
{
    public GetEmployeeSalaryPackagesQueryValidator()
    {
        RuleFor(x => x.PageNumber).GreaterThan(0);
        RuleFor(x => x.PageSize).InclusiveBetween(1, 100);
        RuleFor(x => x.EmployeeId).NotEqual(Guid.Empty).When(x => x.EmployeeId.HasValue);
        RuleFor(x => x.PayrollGroupId).NotEqual(Guid.Empty).When(x => x.PayrollGroupId.HasValue);
    }
}

public sealed class GetEmployeeSalaryPackagesQueryHandler
    : IQueryHandler<GetEmployeeSalaryPackagesQuery, PagedResult<EmployeeSalaryPackageDto>>
{
    private readonly IEmployeeSalaryPackageRepository _packageRepository;

    public GetEmployeeSalaryPackagesQueryHandler(IEmployeeSalaryPackageRepository packageRepository)
    {
        _packageRepository = packageRepository;
    }

    public async Task<PagedResult<EmployeeSalaryPackageDto>> Handle(
        GetEmployeeSalaryPackagesQuery request,
        CancellationToken cancellationToken)
    {
        var filter = new EmployeeSalaryPackageFilter(
            request.PageNumber,
            request.PageSize,
            request.EmployeeId,
            request.PayrollGroupId,
            request.IncludeInactive);

        var packages = await _packageRepository.GetPagedAsync(filter, cancellationToken);
        return packages.ToDtoResult();
    }
}
