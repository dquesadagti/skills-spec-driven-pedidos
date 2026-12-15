using PedidosWeb.Application.Abstractions.Repositories;
using PedidosWeb.Domain.Pedidos;

namespace PedidosWeb.UnitTests.Common;

public sealed class PedidoRepositoryFake : IPedidoRepository
{
    private readonly List<Pedido> _pedidos;

    public PedidoRepositoryFake(IEnumerable<Pedido> pedidos)
    {
        _pedidos = pedidos.ToList();
    }

    public Task<Pedido?> ObtenerPorIdAsync(int id, CancellationToken cancellationToken)
    {
        return Task.FromResult(_pedidos.FirstOrDefault(p => p.Id == id));
    }

    public Task<IReadOnlyList<Pedido>> ObtenerTodosAsync(CancellationToken cancellationToken)
    {
        return Task.FromResult<IReadOnlyList<Pedido>>(_pedidos);
    }
}
