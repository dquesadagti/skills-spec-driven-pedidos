using Microsoft.AspNetCore.Mvc;
using PedidosWeb.Application.Common.Results;

namespace PedidosWeb.API.Common.Helpers;

/// <summary>
/// Traduce los errores de negocio a respuestas ProblemDetails.
/// </summary>
public static class ResultadoHttpHelper
{
    public static IActionResult ProblemaDesdeError(ControllerBase controller, Error error)
    {
        var estado = error.Tipo switch
        {
            EnumTipoError.Validacion => StatusCodes.Status400BadRequest,
            EnumTipoError.NoEncontrado => StatusCodes.Status404NotFound,
            EnumTipoError.Conflicto => StatusCodes.Status409Conflict,
            _ => StatusCodes.Status500InternalServerError
        };

        var problema = new ProblemDetails
        {
            Status = estado,
            Title = error.Mensaje
        };
        problema.Extensions["codigo"] = error.Codigo;

        return controller.StatusCode(estado, problema);
    }
}
