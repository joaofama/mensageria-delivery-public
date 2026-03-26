using DeliveryHub.Contracts.Events;
using DeliveryHub.Pagamentos.Application.Commands;
using MassTransit;
using MediatR;

namespace DeliveryHub.Pagamentos.Worker.Consumers;

public class PedidoCriadoConsumer : IConsumer<PedidoCriadoEvent>
{
    private readonly IMediator _mediator;
    private readonly ILogger<PedidoCriadoConsumer> _logger;

    public PedidoCriadoConsumer(IMediator mediator, ILogger<PedidoCriadoConsumer> logger)
    {
        _mediator = mediator;
        _logger = logger;
    }

    public async Task Consume(ConsumeContext<PedidoCriadoEvent> contexto)
    {
        var evento = contexto.Message;

        try
        {
            _logger.LogInformation("Recebendo evento de Pedido Criado: {PedidoId}", evento.PedidoId);

            // 1. [MAPEAMENTO] Itens para o DTO do comando interno
            var itensComando = evento.Itens.Select(i => new ItemPagamentoDto(
                i.Nome,
                i.Quantidade,
                i.PrecoUnitario
            )).ToList();

            // 2. [CORREÇÃO] Instanciação com os 6 parâmetros obrigatórios
            // A ordem deve ser: PedidoId, ValorTotal, ClienteNome, EnderecoEntrega, MetodoPagamento, Itens
            var comando = new ProcessarPagamentoCommand(
                evento.PedidoId,
                evento.ValorTotal,
                evento.ClienteNome,
                evento.EnderecoEntrega, // <-- ADICIONADO (4º argumento)
                evento.MetodoPagamento,
                itensComando
            );

            await _mediator.Send(comando);

            _logger.LogInformation("Comando ProcessarPagamento enviado para o Mediator. Pedido: {PedidoId}", evento.PedidoId);
        }
        catch (NotSupportedException ex)
        {
            _logger.LogWarning("Pedido {PedidoId} ignorado: {Mensagem}", evento.PedidoId, ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro crítico no Consumer de Pagamento do Pedido {PedidoId}.", evento.PedidoId);
            throw; // Permite o retry do MassTransit
        }
    }
}