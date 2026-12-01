using System.ComponentModel.DataAnnotations;
using ec.edu.espe.trackfast.Exceptions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc.Infrastructure;

namespace ec.edu.espe.trackfast.Controllers;

/// <summary>
/// Traduce únicamente los errores esperados del servicio de clientes.
/// El manejador global de errores del proyecto se implementa en su propia tarea.
/// </summary>
public sealed class ClienteExceptionFilterAttribute : ExceptionFilterAttribute
{
    public override void OnException(ExceptionContext context)
    {
        var (estado, titulo) = context.Exception switch
        {
            ClienteNoEncontradoException => (StatusCodes.Status404NotFound, "Cliente no encontrado"),
            ReglaNegocioException => (StatusCodes.Status409Conflict, "Conflicto de negocio"),
            ValidationException => (StatusCodes.Status400BadRequest, "Datos inválidos"),
            _ => (0, string.Empty)
        };

        if (estado == 0)
        {
            return;
        }

        var factory = context.HttpContext.RequestServices.GetRequiredService<ProblemDetailsFactory>();
        context.Result = new ObjectResult(factory.CreateProblemDetails(
            context.HttpContext, estado, titulo, detail: context.Exception.Message))
        {
            StatusCode = estado,
            ContentTypes = { "application/problem+json" }
        };
        context.ExceptionHandled = true;
    }
}
