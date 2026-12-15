using PedidosWeb.Application.Common.Results;

namespace PedidosWeb.Application.Messages;

/// <summary>
/// Errores de negocio de la funcionalidad de pedidos.
/// </summary>
public static class PedidoErrores
{
    public static readonly Error NoEncontrado = new(
        "Pedido.NoEncontrado",
        "El pedido solicitado no existe.",
        EnumTipoError.NoEncontrado);
}
