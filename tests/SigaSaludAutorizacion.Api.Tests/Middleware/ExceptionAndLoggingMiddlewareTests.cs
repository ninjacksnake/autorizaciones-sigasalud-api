using System.Text.Json;
using FluentValidation;
using FluentValidation.Results;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using SigaSaludAutorizacion.Api.Middleware;
using SigaSaludAutorizacion.Application.Commons.Exceptions;
using SigaSaludAutorizacion.Domain.Exceptions;

namespace SigaSaludAutorizacion.Api.Tests.Middleware;

public class ExceptionAndLoggingMiddlewareTests
{
    private static DefaultHttpContext CreateHttpContext()
    {
        var context = new DefaultHttpContext();
        context.Response.Body = new MemoryStream();
        context.TraceIdentifier = "trace-test-123";
        return context;
    }

    [Theory]
    [MemberData(nameof(ExceptionCases))]
    public async Task ExceptionHandlingMiddleware_ShouldMapKnownExceptionsToExpectedStatusCodes(
        Exception exceptionToThrow,
        int expectedStatusCode)
    {
        var middleware = new ExceptionHandlingMiddleware(
            _ => Task.FromException(exceptionToThrow),
            NullLogger<ExceptionHandlingMiddleware>.Instance);

        var context = CreateHttpContext();
        await middleware.InvokeAsync(context);

        Assert.Equal(expectedStatusCode, context.Response.StatusCode);
        Assert.StartsWith("application/problem+json", context.Response.ContentType);

        context.Response.Body.Position = 0;
        var problem = await JsonSerializer.DeserializeAsync<ProblemDetails>(context.Response.Body);
        Assert.NotNull(problem);
        Assert.Equal(expectedStatusCode, problem.Status);
    }

    public static TheoryData<Exception, int> ExceptionCases => new()
    {
        { new ValidationException([new ValidationFailure("AffiliateId", "Required")]), StatusCodes.Status400BadRequest },
        { new InvalidCredentialException(), StatusCodes.Status401Unauthorized },
        { new NotFoundException("Not found"), StatusCodes.Status404NotFound },
        { new ConflictException("Conflict"), StatusCodes.Status409Conflict },
        { new DbUpdateConcurrencyException("Concurrency"), StatusCodes.Status409Conflict },
        { new DomainException("Business rule"), StatusCodes.Status422UnprocessableEntity },
        { new InvalidOperationException("Boom"), StatusCodes.Status500InternalServerError }
    };

    [Fact]
    public async Task ExceptionHandlingMiddleware_WhenRequestCanceled_ShouldRethrow()
    {
        using var cts = new CancellationTokenSource();
        cts.Cancel();

        var context = CreateHttpContext();
        context.RequestAborted = cts.Token;

        var middleware = new ExceptionHandlingMiddleware(
            _ => Task.FromException(new OperationCanceledException(cts.Token)),
            NullLogger<ExceptionHandlingMiddleware>.Instance);

        await Assert.ThrowsAsync<OperationCanceledException>(() => middleware.InvokeAsync(context));
    }

    [Fact]
    public async Task RequestLoggingMiddleware_ShouldInvokeNextAndPreserveStatusCode()
    {
        var context = CreateHttpContext();
        context.Request.Method = HttpMethods.Get;
        context.Request.Path = "/api/authorizations";

        var middleware = new RequestLoggingMiddleware(
            ctx =>
            {
                ctx.Response.StatusCode = StatusCodes.Status200OK;
                return Task.CompletedTask;
            },
            NullLogger<RequestLoggingMiddleware>.Instance);

        await middleware.InvokeAsync(context);

        Assert.Equal(StatusCodes.Status200OK, context.Response.StatusCode);
    }
}
