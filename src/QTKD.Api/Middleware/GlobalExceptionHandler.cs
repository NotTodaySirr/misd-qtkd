using System.Diagnostics;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using QTKD.Api.Exceptions;

namespace QTKD.Api.Middleware;

public sealed class GlobalExceptionHandler(
    IProblemDetailsService problemDetailsService,
    ILogger<GlobalExceptionHandler> logger) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        var duplicateMessage = GetDuplicateMessage(exception);
        var (status, title) = exception switch
        {
            DomainValidationException => (StatusCodes.Status400BadRequest, "Validation failed"),
            EntityNotFoundException => (StatusCodes.Status404NotFound, "Resource not found"),
            BusinessRuleException => (StatusCodes.Status409Conflict, "Business rule violation"),
            _ when duplicateMessage is not null => (StatusCodes.Status409Conflict, "Duplicate value"),
            _ => (StatusCodes.Status500InternalServerError, "An unexpected error occurred")
        };

        if (status == StatusCodes.Status500InternalServerError)
        {
            logger.LogError(exception, "Unhandled exception for {Method} {Path}", httpContext.Request.Method, httpContext.Request.Path);
        }

        ProblemDetails problem = exception is DomainValidationException validation
            ? new ValidationProblemDetails(validation.Errors)
            : new ProblemDetails();

        problem.Status = status;
        problem.Title = title;
        problem.Type = $"https://httpstatuses.com/{status}";
        problem.Detail = status == StatusCodes.Status500InternalServerError
            ? "An unexpected error occurred. Please try again later."
            : duplicateMessage ?? exception.Message;
        problem.Instance = httpContext.Request.Path;
        problem.Extensions["message"] = problem.Detail;
        problem.Extensions["traceId"] = Activity.Current?.Id ?? httpContext.TraceIdentifier;

        httpContext.Response.StatusCode = status;

        var written = await problemDetailsService.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = httpContext,
            ProblemDetails = problem,
            Exception = exception
        });

        if (!written)
        {
            await httpContext.Response.WriteAsJsonAsync(
                problem,
                options: null,
                contentType: "application/problem+json",
                cancellationToken: cancellationToken);
        }

        return true;
    }

    private static string? GetDuplicateMessage(Exception exception)
    {
        // Use the database constraints so simultaneous inserts return the same error as sequential ones.
        if (exception is not DbUpdateException
            { InnerException: PostgresException { SqlState: PostgresErrorCodes.UniqueViolation } postgres })
        {
            return null;
        }

        return postgres.ConstraintName switch
        {
            "IX_Customers_TaxCode" => "A customer with this tax code already exists.",
            "IX_Customers_CustomerCode" => "A customer with this code already exists.",
            "IX_Contracts_ContractNo" => "A contract with this number already exists.",
            "IX_PriceItems_PriceListId_ServiceCode" => "This service code already exists in the price list.",
            _ => null
        };
    }
}
