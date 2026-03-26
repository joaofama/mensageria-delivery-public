using DeliveryHub.Contracts.Events;
using DeliveryHub.Pedidos.Application.Commands;
using MassTransit;
using MediatR;

namespace DeliveryHub.Pedidos.Worker.Consumers
{
    public class AtualizarStatusPedidoPagoConsumer : IConsumer<PagamentoConfirmadoEvent>
    {
        private readonly IMediator _mediator;

        public AtualizarStatusPedidoPagoConsumer(IMediator mediator)
        {
            _mediator = mediator;
        }

        public async Task Consume(ConsumeContext<PagamentoConfirmadoEvent> context)
        {
            var command = new AtualizarStatusPedidoPagoCommand(context.Message.PedidoId);
            await _mediator.Send(command);
        }
    }
}