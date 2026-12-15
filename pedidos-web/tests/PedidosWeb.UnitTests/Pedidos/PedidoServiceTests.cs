using PedidosWeb.Application.Messages;
using PedidosWeb.Application.Services.Pedidos;
using PedidosWeb.Domain.Pedidos;
using PedidosWeb.UnitTests.Common;

namespace PedidosWeb.UnitTests.Pedidos;

public sealed class PedidoServiceTests
{
    [Fact]
    public async Task ObtenerPorId_PedidoExiste_RetornaPedido()
    {
        var pedido = new Pedido
        {
            Id = 7,
            CodigoCliente = "C004",
            NombreCliente = "Distribuidora Monteverde",
            CodigoVendedor = "V02",
            Fecha = new DateOnly(2026, 9, 13),
            Estado = EnumEstadoPedido.Pendiente,
            Total = 274973.25m
        };
        var servicio = new PedidoService(new PedidoRepositoryFake([pedido]));

        var resultado = await servicio.ObtenerPorIdAsync(7, CancellationToken.None);

        Assert.True(resultado.EsExitoso);
        Assert.Equal(7, resultado.Valor?.Id);
        Assert.Equal("C004", resultado.Valor?.CodigoCliente);
        Assert.Equal("Pendiente", resultado.Valor?.Estado);
    }

    [Fact]
    public async Task ObtenerPorId_PedidoNoExiste_RetornaFailNoEncontrado()
    {
        var servicio = new PedidoService(new PedidoRepositoryFake([]));

        var resultado = await servicio.ObtenerPorIdAsync(99, CancellationToken.None);

        Assert.False(resultado.EsExitoso);
        Assert.Equal(PedidoErrores.NoEncontrado.Codigo, resultado.Error?.Codigo);
    }
}
