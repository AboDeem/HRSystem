using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SMIT.HR.API.Contracts.Employees;
using SMIT.HR.Application.Common.Models;
using SMIT.HR.Application.Common.Security;
using SMIT.HR.Application.Employees.Commands.AssignEmployeeManager;
using SMIT.HR.Application.Employees.Commands.ChangeEmployeeStatus;
using SMIT.HR.Application.Employees.Commands.CreateEmployee;
using SMIT.HR.Application.Employees.Commands.UpdateEmployee;
using SMIT.HR.Application.Employees.Dtos;
using SMIT.HR.Application.Employees.Queries.GetEmployeeById;
using SMIT.HR.Application.Employees.Queries.GetEmployees;

namespace SMIT.HR.API.Controllers;

[ApiController]
[Route("api/employees")]
[Authorize(Policy = AuthorizationPolicies.HrOrAdmin)]
// Thin REST controller: accepts HTTP input and delegates business work to MediatR.
// Controller خفيف: يستقبل طلبات HTTP ويفوض منطق العمل إلى MediatR.
public sealed class EmployeesController : ControllerBase
{
    private readonly ISender _sender;

    public EmployeesController(ISender sender)
    {
        _sender = sender;
    }

    [HttpGet]
    [ProducesResponseType(typeof(PagedResult<EmployeeListItemDto>), StatusCodes.Status200OK)]
    // Lists employees through query-string paging and filters.
    // يعرض قائمة الموظفين باستخدام pagination و filters من query string.
    public async Task<ActionResult<PagedResult<EmployeeListItemDto>>> GetEmployees(
        [FromQuery] GetEmployeesRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _sender.Send(
            new GetEmployeesQuery(
                request.PageNumber,
                request.PageSize,
                request.Search,
                request.DepartmentCode,
                request.Status),
            cancellationToken);

        return Ok(result);
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(EmployeeDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    // Returns a stable employee DTO without exposing persistence entities.
    // يرجع DTO ثابتة للموظف بدون كشف كيانات التخزين.
    public async Task<ActionResult<EmployeeDto>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var employee = await _sender.Send(new GetEmployeeByIdQuery(id), cancellationToken);
        return Ok(employee);
    }

    [HttpPost]
    [ProducesResponseType(typeof(EmployeeDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    // Creates an employee and returns the REST location through CreatedAtAction.
    // ينشئ الموظف ويرجع رابط المورد باستخدام CreatedAtAction.
    public async Task<ActionResult<EmployeeDto>> Create(
        [FromBody] CreateEmployeeRequest request,
        CancellationToken cancellationToken)
    {
        var employee = await _sender.Send(
            new CreateEmployeeCommand(
                request.EmployeeNumber,
                request.FullNameEnglish,
                request.FullNameArabic,
                request.DocumentType,
                request.DocumentNumber,
                request.DateOfBirth,
                request.HireDate,
                request.Gender,
                request.IsSaudiNational,
                request.IsGosiEligible,
                request.WorkEmail,
                request.PersonalEmail,
                request.MobileNumber,
                request.DepartmentCode,
                request.DepartmentName,
                request.JobTitle,
                request.WorkLocation,
                request.ManagerEmployeeId,
                request.DepartmentId,
                request.BranchId,
                request.JobTitleId,
                request.BankName,
                request.Iban),
            cancellationToken);

        return CreatedAtAction(nameof(GetById), new { id = employee.Id }, employee);
    }

    [HttpPut("{id:guid}")]
    [ProducesResponseType(typeof(EmployeeDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    // Updates employee profile data while domain rules stay inside handlers and aggregates.
    // يحدث بيانات الموظف مع بقاء قواعد الدومين داخل handlers و aggregates.
    public async Task<ActionResult<EmployeeDto>> Update(
        Guid id,
        [FromBody] UpdateEmployeeRequest request,
        CancellationToken cancellationToken)
    {
        var employee = await _sender.Send(
            new UpdateEmployeeCommand(
                id,
                request.EmployeeNumber,
                request.FullNameEnglish,
                request.FullNameArabic,
                request.DocumentType,
                request.DocumentNumber,
                request.DateOfBirth,
                request.HireDate,
                request.Gender,
                request.IsSaudiNational,
                request.IsGosiEligible,
                request.WorkEmail,
                request.PersonalEmail,
                request.MobileNumber,
                request.DepartmentCode,
                request.DepartmentName,
                request.JobTitle,
                request.WorkLocation,
                request.ManagerEmployeeId,
                request.DepartmentId,
                request.BranchId,
                request.JobTitleId,
                request.BankName,
                request.Iban),
            cancellationToken);

        return Ok(employee);
    }

    [HttpPut("{id:guid}/status")]
    [ProducesResponseType(typeof(EmployeeDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    // Changes employment lifecycle status, including termination-date rules.
    // يغير حالة دورة التوظيف بما يشمل قواعد تاريخ الإنهاء.
    public async Task<ActionResult<EmployeeDto>> ChangeStatus(
        Guid id,
        [FromBody] ChangeEmployeeStatusRequest request,
        CancellationToken cancellationToken)
    {
        var employee = await _sender.Send(
            new ChangeEmployeeStatusCommand(id, request.Status, request.TerminationDate),
            cancellationToken);

        return Ok(employee);
    }

    [HttpPut("{id:guid}/manager")]
    [ProducesResponseType(typeof(EmployeeDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<EmployeeDto>> AssignManager(
        Guid id,
        [FromBody] AssignEmployeeManagerRequest request,
        CancellationToken cancellationToken)
    {
        var employee = await _sender.Send(
            new AssignEmployeeManagerCommand(id, request.ManagerEmployeeId),
            cancellationToken);

        return Ok(employee);
    }
}
