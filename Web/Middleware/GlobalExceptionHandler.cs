using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace Web.Middleware;

public class GlobalExceptionHandler : IExceptionHandler
{
    private readonly ILogger<GlobalExceptionHandler> _logger;

    public GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger)
    {
        _logger = logger;
    }

    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        _logger.LogError(exception, "Ha ocurrido una excepción no manejada: {Message}", exception.Message);

        var problemDetails = new ProblemDetails
        {
            Status = StatusCodes.Status500InternalServerError,
            Title = "Error en el servidor",
            Detail = exception.Message,
            Instance = httpContext.Request.Path
        };

        if (exception is KeyNotFoundException)
        {
             problemDetails.Status = StatusCodes.Status404NotFound;
             problemDetails.Title = "Recurso no encontrado";
        }
        else if (exception is ArgumentException || exception is ArgumentNullException)
        {
             problemDetails.Status = StatusCodes.Status400BadRequest;
             problemDetails.Title = "Petición incorrecta";
        }

        httpContext.Response.StatusCode = problemDetails.Status.Value;

        await httpContext.Response.WriteAsJsonAsync(problemDetails, cancellationToken);

        return true; 
    }
}
