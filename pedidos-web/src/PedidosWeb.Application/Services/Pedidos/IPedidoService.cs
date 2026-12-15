using PedidosWeb.Application.Common.Results;
using PedidosWeb.Application.DTOs;

namespace PedidosWeb.Application.Services.Pedidos;

/// <summary>
/// Consultas de pedidos para el portal web de vendedores.
/// </summary>
public interface IPedidoService
{
    /// <summary>
    /// Obtiene un pedido por su identificador.
    /// </summary>
    Task<Result<PedidoDto>> ObtenerPorIdAsync(int id, CancellationToken cancellationToken);
}
