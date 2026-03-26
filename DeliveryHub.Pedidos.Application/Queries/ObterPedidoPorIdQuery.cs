using MediatR;
using DeliveryHub.Pedidos.Application.DTOs;

namespace DeliveryHub.Pedidos.Application.Queries;

// Solicita um 'PedidoDto' dado um Guid
public record ObterPedidoPorIdQuery(Guid Id) : IRequest<PedidoDto?>;