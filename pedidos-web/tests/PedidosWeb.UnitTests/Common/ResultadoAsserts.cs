using PedidosWeb.Application.Common.Results;
using PedidosWeb.Application.DTOs;

namespace PedidosWeb.UnitTests.Common;

/// <summary>
/// Verificaciones reutilizables sobre <see cref="Result{T}"/> de listados de pedidos.
/// </summary>
public static class ResultadoAsserts
{
    public static void Validar_Ids_Iguales(Result<IReadOnlyList<PedidoDto>> resultado, params int[] idsEsperados)
    {
        Assert.True(resultado.EsExitoso);
        Assert.Equal(idsEsperados, resultado.Valor!.Select(p => p.Id));
    }

    public static void Validar_Fallo_Con(Result<IReadOnlyList<PedidoDto>> resultado, Error errorEsperado)
    {
        Assert.False(resultado.EsExitoso);
        Assert.Equal(errorEsperado.Codigo, resultado.Error.Codigo);
    }
}
