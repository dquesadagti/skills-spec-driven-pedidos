namespace PedidosWeb.Application.DTOs;

/// <summary>
/// Datos de un pedido que se exponen fuera de la capa de aplicación.
/// </summary>
public sealed class PedidoDto
{
    public int Id { get; set; }

    public string CodigoCliente { get; set; } = string.Empty;

    public string NombreCliente { get; set; } = string.Empty;

    public string CodigoVendedor { get; set; } = string.Empty;

    public DateOnly Fecha { get; set; }

    public string Estado { get; set; } = string.Empty;

    public decimal Total { get; set; }
}
