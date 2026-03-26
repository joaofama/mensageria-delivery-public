using MediatR;

namespace DeliveryHub.Pedidos.Application.Commands
{
    public record AtualizarStatusPedidoPagoCommand(Guid PedidoId) : IRequest<bool>;
}
