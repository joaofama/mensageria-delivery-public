using DeliveryHub.Logistica.Application.DTOs;
using MediatR;

namespace DeliveryHub.Logistica.Application.Queries;

public record ObterEntregaPorPedidoQuery(Guid PedidoId) : IRequest<EntregaDto?>;