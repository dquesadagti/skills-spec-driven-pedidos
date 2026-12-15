using PedidosWeb.Application.Abstractions.Repositories;
using PedidosWeb.Application.Common.Results;
using PedidosWeb.Application.DTOs;
using PedidosWeb.Application.Messages;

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
}
