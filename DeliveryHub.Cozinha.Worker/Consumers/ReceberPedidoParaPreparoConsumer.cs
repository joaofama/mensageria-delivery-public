using DeliveryHub.Contracts.Events;
using DeliveryHub.Cozinha.Application.Commands;
using MassTransit;
using MediatR;

namespace DeliveryHub.Cozinha.Worker.Consumers;

public class ReceberPedidoParaPreparoConsumer : IConsumer<PagamentoConfirmadoEvent>
{
    private readonly IMediator _mediator;
    private readonly ILogger<ReceberPedidoParaPreparoConsumer> _logger;

    public ReceberPedidoParaPreparoConsumer(IMediator mediator, ILogger<ReceberPedidoParaPreparoConsumer> logger)
    {
        _mediator = mediator;
        _logger = logger;
    }

    public async Task Consume(ConsumeContext<PagamentoConfirmadoEvent> context)
    {
        var evento = context.Message;
        _logger.LogInformation("### COZINHA ### Recebendo Pedido Pago: {PedidoId} para o cliente {Cliente}",
            evento.PedidoId, evento.NomeCliente);

        // 1. Mapeamos os itens que vêm no evento para o DTO do Command
        var itensComando = evento.Itens.Select(i => new ItemPedidoCozinhaDto(
            i.Nome,
            i.Quantidade
        )).ToList();

        // 2. Instanciamos o comando com os NOVOS CAMPOS de entrega
        var comando = new ReceberPedidoPagoCommand(
            evento.PedidoId,
            evento.NomeCliente,    // Vem do PagamentoConfirmadoEvent
            evento.EnderecoEntrega, // Vem do PagamentoConfirmadoEvent
            itensComando
        );

        // 3. Enviamos para o Handler processar e salvar no banco da Cozinha
        await _mediator.Send(comando);
    }
}