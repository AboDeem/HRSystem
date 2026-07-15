using FluentValidation;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using SMIT.HR.Application.Common.Exceptions;

namespace SMIT.HR.API.Exceptions;

public sealed class GlobalExceptionHandler : IExceptionHandler
{
    private readonly IProblemDetailsService _problemDetailsService;

    public GlobalExceptionHandler(IProblemDetailsService problemDetailsService)
    {
        _problemDetailsService = problemDetailsService;
    }

    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        var (statusCode, title, detail, errors) = MapException(exception);

        httpContext.Response.StatusCode = statusCode;

        var problemDetails = new ProblemDetails
        {
            Status = statusCode,
            Title = title,
            Detail = detail,
            Instance = httpContext.Request.Path
        };

        problemDetails.Extensions["traceId"] = httpContext.TraceIdentifier;

        if (errors.Count != 0)
        {
            problemDetails.Extensions["errors"] = errors;
        }

        return await _problemDetailsService.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = httpContext,
            ProblemDetails = problemDetails,
            Exception = exception
        });
    }

    private static (int StatusCode, string Title, string Detail, Dictionary<string, string[]> Errors) MapException(
        Exception exception)
    {
        return exception switch
        {
            ValidationException validationException => (
                StatusCodes.Status400BadRequest,
                "Validation failed.",
                "One or more validation errors occurred.",
                validationException.Errors
                    .GroupBy(error => error.PropertyName)
                    .ToDictionary(
                        group => group.Key,
                        group => group.Select(error => error.ErrorMessage).Distinct().ToArray())),
            NotFoundException notFoundException => (
                StatusCodes.Status404NotFound,
                "Resource not found.",
                notFoundException.Message,
                new Dictionary<string, string[]>()),
            ConflictException conflictException => (
                StatusCodes.Status409Conflict,
                "Conflict detected.",
                conflictException.Message,
                new Dictionary<string, string[]>()),
            UnauthorizedException unauthorizedException => (
                StatusCodes.Status401Unauthorized,
                "Unauthorized.",
                unauthorizedException.Message,
                new Dictionary<string, string[]>()),
            ArgumentException argumentException => (
                StatusCodes.Status400BadRequest,
                "Invalid request.",
                argumentException.Message,
                new Dictionary<string, string[]>()),
            InvalidOperationException invalidOperationException
                when IsDomainRuleViolation(invalidOperationException) => (
                    StatusCodes.Status400BadRequest,
                    "Invalid operation.",
                    invalidOperationException.Message,
                    new Dictionary<string, string[]>()),
            _ => (
                StatusCodes.Status500InternalServerError,
                "Server error.",
                "An unexpected error occurred while processing the request.",
                new Dictionary<string, string[]>())
        };
    }

    private static bool IsDomainRuleViolation(InvalidOperationException exception)
    {
        return exception.Message is
            "Hire date cannot be later than the termination date."
            or "Termination date is required when terminating an employee."
            or "Termination date cannot be earlier than hire date.";
    }
}
