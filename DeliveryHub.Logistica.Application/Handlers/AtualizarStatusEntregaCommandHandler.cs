using DeliveryHub.Contracts.Events;
using DeliveryHub.Logistica.Application.Commands;
using DeliveryHub.Logistica.Domain.Interfaces;
using MassTransit;
using MediatR;
using Microsoft.Extensions.Logging; 

namespace DeliveryHub.Logistica.Application.Handlers;

public class AtualizarStatusEntregaCommandHandler : IRequestHandler<AtualizarStatusEntregaCommand, bool>
{
    private readonly IEntregaRepository _entregaRepository;
    private readonly IPublishEndpoint _publishEndpoint; // <--- Adicionado
    private readonly ILogger<AtualizarStatusEntregaCommandHandler> _logger;

    public AtualizarStatusEntregaCommandHandler(
        IEntregaRepository entregaRepository,
        IPublishEndpoint publishEndpoint, // <--- Injetado
        ILogger<AtualizarStatusEntregaCommandHandler> logger)
    {
        _entregaRepository = entregaRepository;
        _publishEndpoint = publishEndpoint;
        _logger = logger;
    }

    public async Task<bool> Handle(AtualizarStatusEntregaCommand request, CancellationToken cancellationToken)
    {
        // 1. Busca a entrega
        var entrega = await _entregaRepository.ObterPorPedidoIdAsync(request.PedidoId);

        if (entrega == null)
        {
            _logger.LogWarning("Entrega {Id} não encontrada.", request.PedidoId);
            return false;
        }

        try
        {
            // 2. Regra de Negócio + Publicação de Evento
            switch (request.Acao.ToLower())
            {
                case "coletar":
                    entrega.IniciarDeslocamento();
                    // Publica evento para o serviço de Pedidos
                    await _publishEndpoint.Publish(new PedidoEmTransporteEvent(request.PedidoId, DateTime.UtcNow), cancellationToken);
                    break;

                case "entregar":
                    entrega.ConfirmarEntrega();
                    // Publica evento final
                    await _publishEndpoint.Publish(new PedidoEntregueEvent(request.PedidoId, DateTime.UtcNow), cancellationToken);
                    break;

                default:
                    throw new InvalidOperationException("Ação de logística inválida.");
            }

            // 3. Persiste a mudança
            await _entregaRepository.AtualizarAsync(entrega);

            _logger.LogInformation("Entrega {Id} atualizada para o status {Status}", entrega.Id, entrega.Status);
            return true;
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogError(ex, "Erro de regra de negócio ao atualizar entrega {Id}.", request.PedidoId);
            return false;
        }
    }
}