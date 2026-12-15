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

    public static readonly Error FechasRequeridas = new(
        "Pedido.FechasRequeridas",
        "Debe indicar las fechas desde y hasta.",
        EnumTipoError.Validacion);

    public static readonly Error RangoFechasInvalido = new(
        "Pedido.RangoFechasInvalido",
        "La fecha desde no puede ser posterior a la fecha hasta.",
        EnumTipoError.Validacion);

    public static readonly Error EstadoInvalido = new(
        "Pedido.EstadoInvalido",
        "El estado indicado no es válido.",
        EnumTipoError.Validacion);

    public static readonly Error PaginacionInvalida = new(
        "Pedido.PaginacionInvalida",
        "La página debe ser 1 o mayor y el tamaño de página debe estar entre 1 y 50.",
        EnumTipoError.Validacion);
}
