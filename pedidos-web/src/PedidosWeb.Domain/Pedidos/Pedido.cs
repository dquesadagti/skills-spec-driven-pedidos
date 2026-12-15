namespace PedidosWeb.Domain.Pedidos;

/// <summary>
/// Pedido de venta registrado por un vendedor para un cliente.
/// </summary>
public class Pedido
{
    public int Id { get; set; }

    public string CodigoCliente { get; set; } = string.Empty;

    public string NombreCliente { get; set; } = string.Empty;

    public string CodigoVendedor { get; set; } = string.Empty;

    public DateOnly Fecha { get; set; }

    public EnumEstadoPedido Estado { get; set; }

    /// <summary>
    /// Monto total del pedido en colones.
    /// </summary>
    public decimal Total { get; set; }
}
