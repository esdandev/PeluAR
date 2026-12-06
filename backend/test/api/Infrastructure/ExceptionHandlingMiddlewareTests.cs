using System.Text.Json;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging.Abstractions;
using PeluAR.Api.Infrastructure;
using PeluAR.Application.Common;
using PeluAR.Domain;

namespace PeluAR.Api.Tests.Infrastructure;

public sealed class ExceptionHandlingMiddlewareTests
{
    [Fact]
    public async Task DomainException_ReturnsConflictProblemDetails()
    {
        var context = CreateContext();
        RequestDelegate next = _ => throw new DomainException("rule");
        var middleware = new ExceptionHandlingMiddleware(next, NullLogger<ExceptionHandlingMiddleware>.Instance);

        await middleware.InvokeAsync(context);

        await AssertProblem(context, StatusCodes.Status409Conflict, "business_rule_violation");
    }

    [Fact]
    public async Task NotFoundException_ReturnsNotFoundProblemDetails()
    {
        var context = CreateContext();
        RequestDelegate next = _ => throw new NotFoundException("missing");
        var middleware = new ExceptionHandlingMiddleware(next, NullLogger<ExceptionHandlingMiddleware>.Instance);

        await middleware.InvokeAsync(context);

        await AssertProblem(context, StatusCodes.Status404NotFound, "not_found");
    }

    [Fact]
    public async Task UnexpectedException_ReturnsInternalServerErrorWithoutDetail()
    {
        var context = CreateContext();
        RequestDelegate next = _ => throw new InvalidOperationException("boom");
        var middleware = new ExceptionHandlingMiddleware(next, NullLogger<ExceptionHandlingMiddleware>.Instance);

        await middleware.InvokeAsync(context);

        await AssertProblem(context, StatusCodes.Status500InternalServerError, "internal_error");
    }

    [Fact]
    public async Task UnauthorizedAccessException_ReturnsUnauthorizedProblemDetails()
    {
        var context = CreateContext();
        RequestDelegate next = _ => throw new UnauthorizedAccessException("denied");
        var middleware = new ExceptionHandlingMiddleware(next, NullLogger<ExceptionHandlingMiddleware>.Instance);

        await middleware.InvokeAsync(context);

        await AssertProblem(context, StatusCodes.Status401Unauthorized, "unauthorized");
    }

    private static DefaultHttpContext CreateContext()
    {
        var context = new DefaultHttpContext();
        context.Request.Path = "/test";
        context.Response.Body = new MemoryStream();
        return context;
    }

    private static async Task AssertProblem(DefaultHttpContext context, int status, string code)
    {
        Assert.Equal(status, context.Response.StatusCode);
        Assert.Equal("application/problem+json", context.Response.ContentType);

        context.Response.Body.Position = 0;
        using var document = await JsonDocument.ParseAsync(context.Response.Body);
        Assert.Equal(status, document.RootElement.GetProperty("status").GetInt32());
        Assert.Equal(code, document.RootElement.GetProperty("code").GetString());
    }
}
