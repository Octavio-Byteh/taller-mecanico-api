using Microsoft.AspNetCore.Mvc;
using TallerMecanico.Api.Exceptions;

namespace TallerMecanico.Api.Middleware;

/// <summary>
/// Convierte las excepciones en respuestas ProblemDetails (RFC 7807),
/// para que los controladores no necesiten bloques try/catch.
/// </summary>
public class ManejoErroresMiddleware(RequestDelegate next, ILogger<ManejoErroresMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (RecursoNoEncontradoException ex)
        {
            await EscribirProblemaAsync(context, StatusCodes.Status404NotFound, "Recurso no encontrado", ex.Message);
        }
        catch (ReglaNegocioException ex)
        {
            await EscribirProblemaAsync(context, StatusCodes.Status400BadRequest, "Regla de negocio no cumplida", ex.Message);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error no controlado en {Ruta}", context.Request.Path);
            await EscribirProblemaAsync(context, StatusCodes.Status500InternalServerError, "Error interno", "Ocurrió un error inesperado.");
        }
    }

    private static Task EscribirProblemaAsync(HttpContext context, int estado, string titulo, string detalle)
    {
        context.Response.StatusCode = estado;
        var problema = new ProblemDetails
        {
            Status = estado,
            Title = titulo,
            Detail = detalle,
            Instance = context.Request.Path
        };
        return context.Response.WriteAsJsonAsync(problema, options: null, contentType: "application/problem+json");
    }
}
