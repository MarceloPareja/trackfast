using ec.edu.espe.trackfast.Exceptions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc.Infrastructure;

namespace ec.edu.espe.trackfast.Filters;

/// <summary>
/// Traduce las excepciones controladas de Trackfast a respuestas
/// application/problem+json con el código de negocio correspondiente.
/// </summary>
public sealed class TrackfastExceptionFilterAttribute : ExceptionFilterAttribute
{
    public override void OnException(ExceptionContext context)
    {
        if (context.Exception is not TrackfastException exception)
        {
            return;
        }

        var factory = context.HttpContext.RequestServices.GetRequiredService<ProblemDetailsFactory>();
        var problem = factory.CreateProblemDetails(
            context.HttpContext,
            statusCode: exception.StatusCode,
            title: exception.Titulo,
            detail: exception.Message);
        problem.Extensions["codigo"] = exception.Codigo;

        context.Result = new ObjectResult(problem)
        {
            StatusCode = exception.StatusCode,
            ContentTypes = { "application/problem+json" }
        };
        context.ExceptionHandled = true;
    }
}
