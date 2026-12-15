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

    /// <summary>
    /// Lista los pedidos que cumplen los filtros, del más reciente al más antiguo y paginados.
    /// </summary>
    Task<Result<IReadOnlyList<PedidoDto>>> ListarAsync(ListarPedidosFiltro filtro, CancellationToken cancellationToken);
}
