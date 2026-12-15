using PedidosWeb.Application.DTOs;
using PedidosWeb.Domain.Pedidos;

namespace PedidosWeb.Application.Services.Pedidos;

/// <summary>
/// Convierte pedidos del dominio a los datos que expone la aplicación.
/// </summary>
public static class PedidoMapper
{
    public static PedidoDto ADto(Pedido pedido)
    {
        return new PedidoDto
        {
            Id = pedido.Id,
            CodigoCliente = pedido.CodigoCliente,
            NombreCliente = pedido.NombreCliente,
            CodigoVendedor = pedido.CodigoVendedor,
            Fecha = pedido.Fecha,
            Estado = pedido.Estado.ToString(),
            Total = pedido.Total
        };
    }
}
