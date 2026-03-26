using DeliveryHub.Cozinha.Application.DTOs;
using MediatR;

namespace DeliveryHub.Cozinha.Application.Queries
{
    public record ObterStatusPreparoQuery(Guid PedidoId) : IRequest<PreparoDto?>;
}
