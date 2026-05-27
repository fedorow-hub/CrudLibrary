using CrudLibrary.Contracts.Errors;
using CrudLibrary.Exceptions;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CrudLibrary.Middleware;

public sealed class CrudExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;

    public CrudExceptionHandlingMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            await HandleExceptionAsync(context, ex);
        }
    }

    private static async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        var (statusCode, code, title, errors) = exception switch
        {
            CrudValidationException validationException => (StatusCodes.Status400BadRequest, "validation_error", "Validation failed", validationException.Errors),
            CrudNotFoundException => (StatusCodes.Status404NotFound, "not_found", "Resource not found", default(IDictionary<string, string[]>)),
            CrudConcurrencyException => (StatusCodes.Status409Conflict, "concurrency_conflict", "Concurrency conflict", default(IDictionary<string, string[]>)),
            _ => (StatusCodes.Status500InternalServerError, "unexpected_error", "Unexpected server error", default(IDictionary<string, string[]>))
        };

        var payload = new ProblemDetails
        {
            Status = statusCode,
            Title = title,
            Detail = exception.Message
        };

        payload.Extensions["error"] = new ApiError
        {
            Code = code,
            Message = exception.Message,
            Errors = errors
        };

        context.Response.ContentType = "application/problem+json";
        context.Response.StatusCode = statusCode;
        await context.Response.WriteAsJsonAsync(payload);
    }
}
