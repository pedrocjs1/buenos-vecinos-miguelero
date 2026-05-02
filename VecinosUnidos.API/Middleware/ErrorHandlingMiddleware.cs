using System.Text.Json;
using VecinosUnidos.Core.Exceptions;

namespace VecinosUnidos.API.Middleware;

public class ErrorHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ErrorHandlingMiddleware> _logger;

    public ErrorHandlingMiddleware(RequestDelegate next, ILogger<ErrorHandlingMiddleware> logger)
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
        catch (DomainException ex)
        {
            _logger.LogWarning(ex, "Error de dominio: {Message}", ex.Message);
            await WriteProblem(context, ex.StatusCode, ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error no controlado");
            await WriteProblem(context, StatusCodes.Status500InternalServerError, "Ocurrió un error inesperado.");
        }
    }

    private static Task WriteProblem(HttpContext context, int status, string detail)
    {
        if (context.Response.HasStarted) return Task.CompletedTask;

        context.Response.Clear();
        context.Response.StatusCode = status;
        context.Response.ContentType = "application/problem+json";

        var payload = new
        {
            type = $"https://httpstatuses.io/{status}",
            title = ReasonPhrases.Get(status),
            status,
            detail,
            traceId = context.TraceIdentifier
        };

        return context.Response.WriteAsync(JsonSerializer.Serialize(payload));
    }

    private static class ReasonPhrases
    {
        public static string Get(int status) => status switch
        {
            400 => "Solicitud inválida",
            401 => "No autorizado",
            403 => "Prohibido",
            404 => "No encontrado",
            409 => "Conflicto",
            _ => "Error"
        };
    }
}
