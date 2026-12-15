namespace PedidosWeb.Application.DTOs;

/// <summary>
/// Criterios para listar pedidos: filtros opcionales, rango de fechas obligatorio y paginación.
/// </summary>
public sealed class ListarPedidosFiltro
{
    public const int PaginaPorDefecto = 1;

    public const int TamanoPaginaPorDefecto = 10;

    public const int TamanoPaginaMaximo = 50;

    public string? Cliente { get; init; }

    public string? Estado { get; init; }

    public DateOnly? Desde { get; init; }

    public DateOnly? Hasta { get; init; }

    public int Pagina { get; init; } = PaginaPorDefecto;

    public int TamanoPagina { get; init; } = TamanoPaginaPorDefecto;
}
