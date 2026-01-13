using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PcInventory.Domain.Exceptions;
using System.Text.Json;

namespace PcInventory.API.Middleware;

public class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;

    public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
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

    private async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        var (statusCode, problemDetails) = exception switch
        {
            // Domain Exceptions
            EntityNotFoundException entityNotFound => (
                StatusCodes.Status404NotFound,
                new ProblemDetails
                {
                    Status = StatusCodes.Status404NotFound,
                    Title = "Entity Not Found",
                    Detail = entityNotFound.Message,
                    Extensions = { ["code"] = entityNotFound.Code, ["entityType"] = entityNotFound.EntityType }
                }),

            ConcurrencyException concurrencyEx => (
                StatusCodes.Status409Conflict,
                new ProblemDetails
                {
                    Status = StatusCodes.Status409Conflict,
                    Title = "Concurrency Conflict",
                    Detail = concurrencyEx.Message,
                    Extensions = { ["code"] = concurrencyEx.Code }
                }),

            BusinessRuleException businessRuleEx => (
                StatusCodes.Status400BadRequest,
                new ProblemDetails
                {
                    Status = StatusCodes.Status400BadRequest,
                    Title = "Business Rule Violation",
                    Detail = businessRuleEx.Message,
                    Extensions = { ["code"] = businessRuleEx.Code, ["rule"] = businessRuleEx.RuleName }
                }),

            DomainException domainEx => (
                StatusCodes.Status400BadRequest,
                new ProblemDetails
                {
                    Status = StatusCodes.Status400BadRequest,
                    Title = "Domain Error",
                    Detail = domainEx.Message,
                    Extensions = { ["code"] = domainEx.Code }
                }),

            // FluentValidation
            ValidationException validationEx => (
                StatusCodes.Status400BadRequest,
                new ProblemDetails
                {
                    Status = StatusCodes.Status400BadRequest,
                    Title = "Validation Error",
                    Detail = "One or more validation errors occurred.",
                    Extensions = { ["errors"] = validationEx.Errors.Select(e => new { e.PropertyName, e.ErrorMessage }) }
                }),

            // EF Core Exceptions
            DbUpdateConcurrencyException => (
                StatusCodes.Status409Conflict,
                new ProblemDetails
                {
                    Status = StatusCodes.Status409Conflict,
                    Title = "Concurrency Conflict",
                    Detail = "The record was modified by another user. Please refresh and try again."
                }),

            DbUpdateException dbEx => (
                StatusCodes.Status400BadRequest,
                new ProblemDetails
                {
                    Status = StatusCodes.Status400BadRequest,
                    Title = "Database Error",
                    Detail = GetDbUpdateErrorMessage(dbEx)
                }),

            // Standard Exceptions
            KeyNotFoundException => (
                StatusCodes.Status404NotFound,
                new ProblemDetails
                {
                    Status = StatusCodes.Status404NotFound,
                    Title = "Not Found",
                    Detail = exception.Message
                }),

            ArgumentException argEx => (
                StatusCodes.Status400BadRequest,
                new ProblemDetails
                {
                    Status = StatusCodes.Status400BadRequest,
                    Title = "Bad Request",
                    Detail = argEx.Message
                }),

            InvalidOperationException invalidEx => (
                StatusCodes.Status400BadRequest,
                new ProblemDetails
                {
                    Status = StatusCodes.Status400BadRequest,
                    Title = "Bad Request",
                    Detail = invalidEx.Message
                }),

            UnauthorizedAccessException unauthorizedEx => (
                StatusCodes.Status403Forbidden,
                new ProblemDetails
                {
                    Status = StatusCodes.Status403Forbidden,
                    Title = "Forbidden",
                    Detail = unauthorizedEx.Message
                }),

            OperationCanceledException => (
                StatusCodes.Status408RequestTimeout,
                new ProblemDetails
                {
                    Status = StatusCodes.Status408RequestTimeout,
                    Title = "Request Timeout",
                    Detail = "The request was cancelled or timed out."
                }),

            _ => (
                StatusCodes.Status500InternalServerError,
                new ProblemDetails
                {
                    Status = StatusCodes.Status500InternalServerError,
                    Title = "Internal Server Error",
                    Detail = "An unexpected error occurred."
                })
        };

        // Log based on severity
        if (statusCode >= 500)
        {
            _logger.LogError(exception, "Unhandled exception occurred: {Message}", exception.Message);
        }
        else if (statusCode >= 400)
        {
            _logger.LogWarning(exception, "Client error occurred: {Message}", exception.Message);
        }

        context.Response.StatusCode = statusCode;
        context.Response.ContentType = "application/problem+json";

        var options = new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase };
        await context.Response.WriteAsync(JsonSerializer.Serialize(problemDetails, options));
    }

    private static string GetDbUpdateErrorMessage(DbUpdateException exception)
    {
        // Check for common constraint violations
        var innerMessage = exception.InnerException?.Message ?? exception.Message;

        if (innerMessage.Contains("FOREIGN KEY", StringComparison.OrdinalIgnoreCase))
            return "The operation failed because a referenced entity does not exist.";

        if (innerMessage.Contains("UNIQUE", StringComparison.OrdinalIgnoreCase) ||
            innerMessage.Contains("duplicate", StringComparison.OrdinalIgnoreCase))
            return "The operation failed because a duplicate value already exists.";

        return "A database error occurred while processing your request.";
    }
}

public static class ExceptionHandlingMiddlewareExtensions
{
    public static IApplicationBuilder UseExceptionHandling(this IApplicationBuilder app)
        => app.UseMiddleware<ExceptionHandlingMiddleware>();
}
