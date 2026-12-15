using PedidosWeb.Domain.Pedidos;

namespace PedidosWeb.Application.Abstractions.Repositories;

/// <summary>
/// Acceso a los pedidos registrados.
/// </summary>
public interface IPedidoRepository
{
    Task<Pedido?> ObtenerPorIdAsync(int id, CancellationToken cancellationToken);
}
