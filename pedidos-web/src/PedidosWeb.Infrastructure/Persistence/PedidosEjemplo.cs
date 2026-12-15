using PedidosWeb.Domain.Pedidos;

namespace PedidosWeb.Infrastructure.Persistence;

/// <summary>
/// Datos de ejemplo del portal: 45 pedidos de septiembre a noviembre de 2026.
/// </summary>
public static class PedidosEjemplo
{
    public static IReadOnlyList<Pedido> Todos { get; } =
    [
        Crear(1, "C006", "Panadería Don Pepe", "V02", new DateOnly(2026, 9, 1), EnumEstadoPedido.Pendiente, 52139.50m),
        Crear(2, "C007", "Taller Hermanos Solís", "V03", new DateOnly(2026, 9, 3), EnumEstadoPedido.Confirmado, 89278.25m),
        Crear(3, "C008", "Veterinaria Patitas", "V01", new DateOnly(2026, 9, 5), EnumEstadoPedido.Despachado, 126417.75m),
        Crear(4, "C001", "Ferretería El Roble", "V02", new DateOnly(2026, 9, 7), EnumEstadoPedido.Despachado, 163556.90m),
        Crear(5, "C002", "Supermercado La Esquina", "V03", new DateOnly(2026, 9, 9), EnumEstadoPedido.Cancelado, 200695.00m),
        Crear(6, "C003", "Farmacia San Rafael", "V01", new DateOnly(2026, 9, 11), EnumEstadoPedido.Confirmado, 237834.50m),
        Crear(7, "C004", "Distribuidora Monteverde", "V02", new DateOnly(2026, 9, 13), EnumEstadoPedido.Pendiente, 274973.25m),
        Crear(8, "C005", "Librería Cervantes", "V03", new DateOnly(2026, 9, 15), EnumEstadoPedido.Despachado, 312112.75m),
        Crear(9, "C006", "Panadería Don Pepe", "V01", new DateOnly(2026, 9, 17), EnumEstadoPedido.Confirmado, 349251.90m),
        Crear(10, "C007", "Taller Hermanos Solís", "V02", new DateOnly(2026, 9, 19), EnumEstadoPedido.Pendiente, 386390.00m),
        Crear(11, "C008", "Veterinaria Patitas", "V03", new DateOnly(2026, 9, 21), EnumEstadoPedido.Confirmado, 423529.50m),
        Crear(12, "C001", "Ferretería El Roble", "V01", new DateOnly(2026, 9, 23), EnumEstadoPedido.Despachado, 460668.25m),
        Crear(13, "C002", "Supermercado La Esquina", "V02", new DateOnly(2026, 9, 25), EnumEstadoPedido.Despachado, 17807.75m),
        Crear(14, "C003", "Farmacia San Rafael", "V03", new DateOnly(2026, 9, 27), EnumEstadoPedido.Cancelado, 54946.90m),
        Crear(15, "C004", "Distribuidora Monteverde", "V01", new DateOnly(2026, 9, 29), EnumEstadoPedido.Confirmado, 92085.00m),
        Crear(16, "C005", "Librería Cervantes", "V02", new DateOnly(2026, 10, 1), EnumEstadoPedido.Pendiente, 129224.50m),
        Crear(17, "C006", "Panadería Don Pepe", "V03", new DateOnly(2026, 10, 3), EnumEstadoPedido.Despachado, 166363.25m),
        Crear(18, "C007", "Taller Hermanos Solís", "V01", new DateOnly(2026, 10, 5), EnumEstadoPedido.Confirmado, 203502.75m),
        Crear(19, "C008", "Veterinaria Patitas", "V02", new DateOnly(2026, 10, 7), EnumEstadoPedido.Pendiente, 240641.90m),
        Crear(20, "C001", "Ferretería El Roble", "V03", new DateOnly(2026, 10, 9), EnumEstadoPedido.Confirmado, 277780.00m),
        Crear(21, "C002", "Supermercado La Esquina", "V01", new DateOnly(2026, 10, 11), EnumEstadoPedido.Despachado, 314919.50m),
        Crear(22, "C003", "Farmacia San Rafael", "V02", new DateOnly(2026, 10, 13), EnumEstadoPedido.Despachado, 352058.25m),
        Crear(23, "C004", "Distribuidora Monteverde", "V03", new DateOnly(2026, 10, 15), EnumEstadoPedido.Cancelado, 389197.75m),
        Crear(24, "C005", "Librería Cervantes", "V01", new DateOnly(2026, 10, 17), EnumEstadoPedido.Confirmado, 426336.90m),
        Crear(25, "C006", "Panadería Don Pepe", "V02", new DateOnly(2026, 10, 19), EnumEstadoPedido.Pendiente, 463475.00m),
        Crear(26, "C007", "Taller Hermanos Solís", "V03", new DateOnly(2026, 10, 21), EnumEstadoPedido.Despachado, 20614.50m),
        Crear(27, "C008", "Veterinaria Patitas", "V01", new DateOnly(2026, 10, 23), EnumEstadoPedido.Confirmado, 57753.25m),
        Crear(28, "C001", "Ferretería El Roble", "V02", new DateOnly(2026, 10, 25), EnumEstadoPedido.Pendiente, 94892.75m),
        Crear(29, "C002", "Supermercado La Esquina", "V03", new DateOnly(2026, 10, 27), EnumEstadoPedido.Confirmado, 132031.90m),
        Crear(30, "C003", "Farmacia San Rafael", "V01", new DateOnly(2026, 10, 29), EnumEstadoPedido.Despachado, 169170.00m),
        Crear(31, "C004", "Distribuidora Monteverde", "V02", new DateOnly(2026, 10, 31), EnumEstadoPedido.Despachado, 206309.50m),
        Crear(32, "C005", "Librería Cervantes", "V03", new DateOnly(2026, 11, 2), EnumEstadoPedido.Cancelado, 243448.25m),
        Crear(33, "C006", "Panadería Don Pepe", "V01", new DateOnly(2026, 11, 4), EnumEstadoPedido.Confirmado, 280587.75m),
        Crear(34, "C007", "Taller Hermanos Solís", "V02", new DateOnly(2026, 11, 6), EnumEstadoPedido.Pendiente, 317726.90m),
        Crear(35, "C008", "Veterinaria Patitas", "V03", new DateOnly(2026, 11, 8), EnumEstadoPedido.Despachado, 354865.00m),
        Crear(36, "C001", "Ferretería El Roble", "V01", new DateOnly(2026, 11, 10), EnumEstadoPedido.Confirmado, 392004.50m),
        Crear(37, "C002", "Supermercado La Esquina", "V02", new DateOnly(2026, 11, 12), EnumEstadoPedido.Pendiente, 429143.25m),
        Crear(38, "C003", "Farmacia San Rafael", "V03", new DateOnly(2026, 11, 14), EnumEstadoPedido.Confirmado, 466282.75m),
        Crear(39, "C004", "Distribuidora Monteverde", "V01", new DateOnly(2026, 11, 16), EnumEstadoPedido.Despachado, 23421.90m),
        Crear(40, "C005", "Librería Cervantes", "V02", new DateOnly(2026, 11, 18), EnumEstadoPedido.Despachado, 60560.00m),
        Crear(41, "C006", "Panadería Don Pepe", "V03", new DateOnly(2026, 11, 20), EnumEstadoPedido.Cancelado, 97699.50m),
        Crear(42, "C007", "Taller Hermanos Solís", "V01", new DateOnly(2026, 11, 22), EnumEstadoPedido.Confirmado, 134838.25m),
        Crear(43, "C008", "Veterinaria Patitas", "V02", new DateOnly(2026, 11, 24), EnumEstadoPedido.Pendiente, 171977.75m),
        Crear(44, "C001", "Ferretería El Roble", "V03", new DateOnly(2026, 11, 26), EnumEstadoPedido.Despachado, 209116.90m),
        Crear(45, "C002", "Supermercado La Esquina", "V01", new DateOnly(2026, 11, 28), EnumEstadoPedido.Confirmado, 246255.00m)
    ];

    private static Pedido Crear(
        int id,
        string codigoCliente,
        string nombreCliente,
        string codigoVendedor,
        DateOnly fecha,
        EnumEstadoPedido estado,
        decimal total)
    {
        return new Pedido
        {
            Id = id,
            CodigoCliente = codigoCliente,
            NombreCliente = nombreCliente,
            CodigoVendedor = codigoVendedor,
            Fecha = fecha,
            Estado = estado,
            Total = total
        };
    }
}
