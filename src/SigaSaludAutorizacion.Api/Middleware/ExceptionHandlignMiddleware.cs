using FluentValidation;
using SigaSaludAutorizacion.Application.Commons.Exceptions;
using Microsoft.AspNetCore.Mvc;

namespace SigaSaludAutorizacion.Api.Middleware;

public sealed class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;

    private readonly ILogger<ExceptionHandlingMiddleware> _logger;

    public ExceptionHandlingMiddleware(
        RequestDelegate next,
        ILogger<ExceptionHandlingMiddleware> logger)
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
        catch (OperationCanceledException)
            when (context.RequestAborted.IsCancellationRequested)
        {
            throw;
        }
        catch (Exception exception)
        {
            if (context.Response.HasStarted)
            {
                throw;
            }

            await HandleExceptionAsync(context, exception);
        }
    }

    private async Task HandleExceptionAsync(
        HttpContext context,
        Exception exception)
    {
        ProblemDetails problem;

        switch (exception)
        {
            case ValidationException validationException:

                var errors = validationException.Errors
                    .GroupBy(x => x.PropertyName)
                    .ToDictionary(
                        group => group.Key,
                        group => group
                            .Select(x => x.ErrorMessage)
                            .Distinct()
                            .ToArray()
                    );

                problem = new ValidationProblemDetails(errors)
                {
                    Status = StatusCodes.Status400BadRequest,
                    Title = "Validation failed."
                };

                break;

            case InvalidCredentialException:

                problem = new ProblemDetails
                {
                    Status = StatusCodes.Status401Unauthorized,
                    Title = "Authentication failed.",
                    Detail = "Invalid email or password."
                };

                break;

            default:

                _logger.LogError(
                    "Unhandled exception of type {ExceptionType}. TraceId: {TraceId}",
                    exception.GetType().Name,
                    context.TraceIdentifier
                );

                problem = new ProblemDetails
                {
                    Status = StatusCodes.Status500InternalServerError,
                    Title = "An unexpected error occurred."
                };

                break;
        }

        problem.Extensions["traceId"] =
            context.TraceIdentifier;

        context.Response.StatusCode = problem.Status!.Value;

        await context.Response.WriteAsJsonAsync(
            problem,
            options: null,
            contentType: "application/problem+json",
            cancellationToken: context.RequestAborted
        );
    }
}