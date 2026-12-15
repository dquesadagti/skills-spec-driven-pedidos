using PedidosWeb.Application.Abstractions.Repositories;
using PedidosWeb.Domain.Pedidos;
using PedidosWeb.Infrastructure.Persistence;

namespace PedidosWeb.Infrastructure.Repositories;

/// <summary>
/// Repositorio de pedidos sobre los datos de ejemplo en memoria.
/// </summary>
public sealed class PedidoRepository : IPedidoRepository
{
    public Task<Pedido?> ObtenerPorIdAsync(int id, CancellationToken cancellationToken)
    {
        var pedido = PedidosEjemplo.Todos.FirstOrDefault(p => p.Id == id);

        return Task.FromResult(pedido);
    }

    public Task<IReadOnlyList<Pedido>> ObtenerTodosAsync(CancellationToken cancellationToken)
    {
        return Task.FromResult(PedidosEjemplo.Todos);
    }
}
