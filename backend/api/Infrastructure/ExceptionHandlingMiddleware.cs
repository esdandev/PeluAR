using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PeluAR.Api.Contracts;
using PeluAR.Application.Common;
using PeluAR.Application.Availability;
using PeluAR.Domain;

namespace PeluAR.Api.Infrastructure;

public sealed class ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (OperationCanceledException) when (context.RequestAborted.IsCancellationRequested)
        {
            // The client disconnected; there is no response to write.
        }
        catch (Exception exception)
        {
            await HandleAsync(context, exception);
        }
    }

    private async Task HandleAsync(HttpContext context, Exception exception)
    {
        if (context.Response.HasStarted)
        {
            logger.LogWarning(exception, "The response already started; the error could not be written.");
            return;
        }

        var (status, code, title, detail) = exception switch
        {
            HolidayProviderException => (503, "holiday_provider_unavailable", "Feriados no disponibles", "No se pudieron consultar los feriados. Intentá nuevamente."),
            DomainException => (409, ErrorCodes.BusinessRule, "Conflicto de negocio", "La operación no se pudo completar por una regla de negocio."),
            ConflictException => (409, ErrorCodes.Conflict, "Conflicto", "La operación entra en conflicto con el estado actual."),
            NotFoundException => (404, ErrorCodes.NotFound, "No encontrado", "El recurso solicitado no existe."),
            UnauthorizedAccessException => (401, ErrorCodes.Unauthorized, "No autorizado", "No tenés permisos para realizar esta operación."),
            DbUpdateConcurrencyException => (409, ErrorCodes.ConcurrencyConflict, "Conflicto de concurrencia", "El recurso fue modificado por otra operación. Intentá de nuevo."),
            DbUpdateException => (409, ErrorCodes.DataConflict, "Conflicto de datos", "La operación entra en conflicto con datos existentes."),
            BadHttpRequestException => (400, ErrorCodes.InvalidRequest, "Solicitud inválida", "La solicitud no se pudo interpretar."),
            _ => (500, ErrorCodes.InternalError, "Error interno", "Ocurrió un error inesperado. Intentá de nuevo más tarde.")
        };

        if (status >= 500)
            logger.LogError(exception, "Unhandled exception.");
        else
            logger.LogWarning("Request failed with status {StatusCode}: {Message}", status, exception.Message);

        var problem = new ProblemDetails
        {
            Status = status,
            Title = title,
            Detail = detail,
            Instance = context.Request.Path
        };
        problem.Extensions["code"] = code;

        context.Response.Clear();
        context.Response.StatusCode = status;
        await context.Response.WriteAsJsonAsync(problem, options: null, contentType: "application/problem+json", cancellationToken: context.RequestAborted);
    }
}
