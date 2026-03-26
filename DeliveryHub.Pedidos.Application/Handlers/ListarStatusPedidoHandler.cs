using DeliveryHub.Pedidos.Application.DTOs;
using DeliveryHub.Pedidos.Application.Queries;
using DeliveryHub.Pedidos.Domain.Interfaces;
using MediatR;

namespace DeliveryHub.Pedidos.Application.Handlers;

public class ListarStatusPedidoHandler : IRequestHandler<ListarStatusPedidoQuery, IEnumerable<StatusPedidoDto>>
{
    private readonly IPedidoRepository _repositorio;

    public ListarStatusPedidoHandler(IPedidoRepository repositorio)
    {
        _repositorio = repositorio;
    }

    public async Task<IEnumerable<StatusPedidoDto>> Handle(ListarStatusPedidoQuery request, CancellationToken cancellationToken)
    {
        // Busca a lista de entidades do banco
        var statusEntities = await _repositorio.ListarStatusDisponiveisAsync();

        // Mapeia para o DTO
        return statusEntities.Select(s => new StatusPedidoDto(s.Id, s.Descricao));
    }
}