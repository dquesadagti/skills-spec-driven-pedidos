using PedidosWeb.Application.Abstractions.Repositories;
using PedidosWeb.Application.Common.Results;
using PedidosWeb.Application.DTOs;
using PedidosWeb.Application.Messages;
using PedidosWeb.Domain.Pedidos;

namespace PedidosWeb.Application.Services.Pedidos;

public sealed class PedidoService : IPedidoService
{
    private readonly IPedidoRepository _pedidoRepository;

    public PedidoService(IPedidoRepository pedidoRepository)
    {
        _pedidoRepository = pedidoRepository;
    }

    public async Task<Result<PedidoDto>> ObtenerPorIdAsync(int id, CancellationToken cancellationToken)
    {
        var pedido = await _pedidoRepository.ObtenerPorIdAsync(id, cancellationToken);

        if (pedido is null)
        {
            return Result<PedidoDto>.Fail(PedidoErrores.NoEncontrado);
        }

        return Result<PedidoDto>.Ok(PedidoMapper.ADto(pedido));
    }

    public async Task<Result<IReadOnlyList<PedidoDto>>> ListarAsync(ListarPedidosFiltro filtro, CancellationToken cancellationToken)
    {
        var error = ValidarFiltro(filtro, out var estado);
        if (error is not null)
        {
            return Result<IReadOnlyList<PedidoDto>>.Fail(error);
        }

        var pedidos = await _pedidoRepository.ObtenerTodosAsync(cancellationToken);

        var pagina = AplicarFiltros(pedidos, filtro, estado)
            .OrderByDescending(p => p.Fecha)
            .ThenByDescending(p => p.Id)
            .Skip((filtro.Pagina - 1) * filtro.TamanoPagina)
            .Take(filtro.TamanoPagina)
            .Select(PedidoMapper.ADto)
            .ToList();

        return Result<IReadOnlyList<PedidoDto>>.Ok(pagina);
    }

    private static Error? ValidarFiltro(ListarPedidosFiltro filtro, out EnumEstadoPedido? estado)
    {
        estado = null;

        if (filtro.Desde is null || filtro.Hasta is null)
        {
            return PedidoErrores.FechasRequeridas;
        }

        if (filtro.Desde > filtro.Hasta)
        {
            return PedidoErrores.RangoFechasInvalido;
        }

        if (!string.IsNullOrWhiteSpace(filtro.Estado))
        {
            estado = InterpretarEstado(filtro.Estado);
            if (estado is null)
            {
                return PedidoErrores.EstadoInvalido;
            }
        }

        if (filtro.Pagina < ListarPedidosFiltro.PaginaPorDefecto
            || filtro.TamanoPagina < 1
            || filtro.TamanoPagina > ListarPedidosFiltro.TamanoPaginaMaximo)
        {
            return PedidoErrores.PaginacionInvalida;
        }

        return null;
    }

    // Enum.IsDefined evita aceptar números como "1" o "99" que TryParse sí interpreta.
    private static EnumEstadoPedido? InterpretarEstado(string texto)
    {
        var esEstado = Enum.TryParse<EnumEstadoPedido>(texto.Trim(), ignoreCase: true, out var estado);

        return esEstado && Enum.IsDefined(estado) ? estado : null;
    }

    private static IEnumerable<Pedido> AplicarFiltros(
        IEnumerable<Pedido> pedidos,
        ListarPedidosFiltro filtro,
        EnumEstadoPedido? estado)
    {
        // OrdinalIgnoreCase ignora mayúsculas pero distingue tildes (RN-01).
        var consulta = pedidos.Where(p => p.Fecha >= filtro.Desde && p.Fecha <= filtro.Hasta);

        if (!string.IsNullOrWhiteSpace(filtro.Cliente))
        {
            consulta = consulta.Where(p => p.NombreCliente.Contains(filtro.Cliente.Trim(), StringComparison.OrdinalIgnoreCase));
        }

        if (estado is not null)
        {
            consulta = consulta.Where(p => p.Estado == estado);
        }

        return consulta;
    }
}
