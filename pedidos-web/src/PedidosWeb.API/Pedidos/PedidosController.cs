using Microsoft.AspNetCore.Mvc;
using PedidosWeb.API.Common.Helpers;
using PedidosWeb.Application.DTOs;
using PedidosWeb.Application.Services.Pedidos;

namespace PedidosWeb.API.Pedidos;

[ApiController]
[Route("api/pedidos")]
public sealed class PedidosController : ControllerBase
{
    private readonly IPedidoService _pedidoService;

    public PedidosController(IPedidoService pedidoService)
    {
        _pedidoService = pedidoService;
    }

    /// <summary>
    /// Consulta un pedido por su identificador.
    /// </summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType<PedidoDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ObtenerPorIdAsync(int id, CancellationToken cancellationToken)
    {
        var resultado = await _pedidoService.ObtenerPorIdAsync(id, cancellationToken);

        return resultado.EsExitoso
            ? Ok(resultado.Valor)
            : ResultadoHttpHelper.ProblemaDesdeError(this, resultado.Error);
    }
}
