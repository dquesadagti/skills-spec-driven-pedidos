using PedidosWeb.Application.Common.Results;
using PedidosWeb.Application.DTOs;
using PedidosWeb.Application.Messages;
using PedidosWeb.Application.Services.Pedidos;
using PedidosWeb.Infrastructure.Persistence;
using PedidosWeb.UnitTests.Common;

namespace PedidosWeb.UnitTests.Pedidos;

/// <summary>
/// Criterios de aceptación de HU-01 (listar pedidos) sobre los 45 pedidos de ejemplo.
/// </summary>
public sealed class PedidoServiceListarTests
{
    private static readonly DateOnly DesdeBase = new(2026, 9, 1);
    private static readonly DateOnly HastaBase = new(2026, 11, 30);

    [Fact]
    public async Task Listar_ClienteMonteverde_RetornaIds39_31_23_15_7()
    {
        // CA-01
        var resultado = await ListarAsync(new ListarPedidosFiltro { Cliente = "Monteverde", Desde = DesdeBase, Hasta = HastaBase });

        AssertIds(resultado, 39, 31, 23, 15, 7);
    }

    [Fact]
    public async Task Listar_EstadoCancelado_RetornaIds41_32_23_14_5()
    {
        // CA-02
        var resultado = await ListarAsync(new ListarPedidosFiltro { Estado = "Cancelado", Desde = DesdeBase, Hasta = HastaBase });

        AssertIds(resultado, 41, 32, 23, 14, 5);
    }

    [Fact]
    public async Task Listar_EstadoCanceladoMinusculas_RetornaLosMismosQueCA02()
    {
        // CA-03
        var resultado = await ListarAsync(new ListarPedidosFiltro { Estado = "cancelado", Desde = DesdeBase, Hasta = HastaBase });

        AssertIds(resultado, 41, 32, 23, 14, 5);
    }

    [Fact]
    public async Task Listar_RangoOctubre_RetornaIds20_19_18_17()
    {
        // CA-04
        var resultado = await ListarAsync(new ListarPedidosFiltro { Desde = new DateOnly(2026, 10, 2), Hasta = new DateOnly(2026, 10, 10) });

        AssertIds(resultado, 20, 19, 18, 17);
    }

    [Fact]
    public async Task Listar_DesdeIgualHasta_RetornaSoloId31()
    {
        // CA-05
        var fecha = new DateOnly(2026, 10, 31);

        var resultado = await ListarAsync(new ListarPedidosFiltro { Desde = fecha, Hasta = fecha });

        AssertIds(resultado, 31);
    }

    [Fact]
    public async Task Listar_ClienteYEstado_RetornaIds39_31()
    {
        // CA-06
        var resultado = await ListarAsync(new ListarPedidosFiltro
        {
            Cliente = "Monteverde",
            Estado = "Despachado",
            Desde = DesdeBase,
            Hasta = HastaBase
        });

        AssertIds(resultado, 39, 31);
    }

    [Fact]
    public async Task Listar_ClienteMonteverdeMinusculas_RetornaLosMismosQueCA01()
    {
        // CA-07
        var resultado = await ListarAsync(new ListarPedidosFiltro { Cliente = "monteverde", Desde = DesdeBase, Hasta = HastaBase });

        AssertIds(resultado, 39, 31, 23, 15, 7);
    }

    [Fact]
    public async Task Listar_ClienteConYSinTilde_SinTildeVacioConTildeRetorna40_32_24_16_8()
    {
        // CA-08
        var sinTilde = await ListarAsync(new ListarPedidosFiltro { Cliente = "libreria", Desde = DesdeBase, Hasta = HastaBase });
        var conTilde = await ListarAsync(new ListarPedidosFiltro { Cliente = "librería", Desde = DesdeBase, Hasta = HastaBase });

        AssertIds(sinTilde);
        AssertIds(conTilde, 40, 32, 24, 16, 8);
    }

    [Fact]
    public async Task Listar_ClienteNoExiste_RetornaListaVaciaExitosa()
    {
        // CA-09
        var resultado = await ListarAsync(new ListarPedidosFiltro { Cliente = "NoExiste", Desde = DesdeBase, Hasta = HastaBase });

        AssertIds(resultado);
    }

    [Fact]
    public async Task Listar_SinPaginacion_RetornaIds45Al36()
    {
        // CA-10
        var resultado = await ListarAsync(new ListarPedidosFiltro { Desde = DesdeBase, Hasta = HastaBase });

        AssertIds(resultado, 45, 44, 43, 42, 41, 40, 39, 38, 37, 36);
    }

    [Fact]
    public async Task Listar_Pagina5Tamano10_RetornaIds5_4_3_2_1()
    {
        // CA-11
        var resultado = await ListarAsync(new ListarPedidosFiltro { Desde = DesdeBase, Hasta = HastaBase, Pagina = 5, TamanoPagina = 10 });

        AssertIds(resultado, 5, 4, 3, 2, 1);
    }

    [Fact]
    public async Task Listar_SinFechas_RetornaFailFechasRequeridas()
    {
        // CA-12
        var resultado = await ListarAsync(new ListarPedidosFiltro { Cliente = "Monteverde" });

        AssertFail(resultado, PedidoErrores.FechasRequeridas);
    }

    [Fact]
    public async Task Listar_SoloDesde_RetornaFailFechasRequeridas()
    {
        // CA-13
        var resultado = await ListarAsync(new ListarPedidosFiltro { Desde = new DateOnly(2026, 10, 2) });

        AssertFail(resultado, PedidoErrores.FechasRequeridas);
    }

    [Fact]
    public async Task Listar_DesdeMayorQueHasta_RetornaFailRangoFechasInvalido()
    {
        // CA-14
        var resultado = await ListarAsync(new ListarPedidosFiltro { Desde = HastaBase, Hasta = DesdeBase });

        AssertFail(resultado, PedidoErrores.RangoFechasInvalido);
    }

    [Fact]
    public async Task Listar_EstadoFoo_RetornaFailEstadoInvalido()
    {
        // CA-15
        var resultado = await ListarAsync(new ListarPedidosFiltro { Estado = "Foo", Desde = DesdeBase, Hasta = HastaBase });

        AssertFail(resultado, PedidoErrores.EstadoInvalido);
    }

    [Theory]
    [InlineData(1, 51)]
    [InlineData(1, 0)]
    [InlineData(0, 10)]
    public async Task Listar_PaginacionFueraDeRango_RetornaFailPaginacionInvalida(int pagina, int tamanoPagina)
    {
        // CA-16
        var resultado = await ListarAsync(new ListarPedidosFiltro
        {
            Desde = DesdeBase,
            Hasta = HastaBase,
            Pagina = pagina,
            TamanoPagina = tamanoPagina
        });

        AssertFail(resultado, PedidoErrores.PaginacionInvalida);
    }

    [Fact]
    public async Task Listar_Pagina6_RetornaListaVaciaExitosa()
    {
        // CA-17
        var resultado = await ListarAsync(new ListarPedidosFiltro { Desde = DesdeBase, Hasta = HastaBase, Pagina = 6, TamanoPagina = 10 });

        AssertIds(resultado);
    }

    private static Task<Result<IReadOnlyList<PedidosWeb.Application.DTOs.PedidoDto>>> ListarAsync(ListarPedidosFiltro filtro)
    {
        var servicio = new PedidoService(new PedidoRepositoryFake(PedidosEjemplo.Todos));

        return servicio.ListarAsync(filtro, CancellationToken.None);
    }

    private static void AssertIds(Result<IReadOnlyList<PedidosWeb.Application.DTOs.PedidoDto>> resultado, params int[] idsEsperados)
    {
        Assert.True(resultado.EsExitoso);
        Assert.Equal(idsEsperados, resultado.Valor!.Select(p => p.Id));
    }

    private static void AssertFail(Result<IReadOnlyList<PedidosWeb.Application.DTOs.PedidoDto>> resultado, Error errorEsperado)
    {
        Assert.False(resultado.EsExitoso);
        Assert.Equal(errorEsperado.Codigo, resultado.Error.Codigo);
    }
}
