using DeliveryHub.Pedidos.Application.DTOs;
using MediatR;

namespace DeliveryHub.Pedidos.Application.Queries;

public record ListarStatusPedidoQuery() : IRequest<IEnumerable<StatusPedidoDto>>;