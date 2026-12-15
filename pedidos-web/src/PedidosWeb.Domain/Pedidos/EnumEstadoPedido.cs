namespace PedidosWeb.Domain.Pedidos;

/// <summary>
/// Estados por los que pasa un pedido desde que se registra.
/// </summary>
public enum EnumEstadoPedido
{
    Pendiente = 1,
    Confirmado = 2,
    Despachado = 3,
    Cancelado = 4
}
