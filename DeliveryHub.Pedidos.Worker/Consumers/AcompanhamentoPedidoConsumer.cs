using DeliveryHub.Contracts.Events;
using DeliveryHub.Pedidos.Domain.Aggregates.PedidoAggregate;
using DeliveryHub.Pedidos.Infrastructure.Data;
using MassTransit;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace DeliveryHub.Pedidos.Worker.Consumers;

public class AcompanhamentoPedidoConsumer :
    IConsumer<PedidoEmPreparoEvent>,
    IConsumer<PedidoProntoEvent>,
    IConsumer<PedidoEmTransporteEvent>,
    IConsumer<PedidoEntregueEvent>
{
    private readonly PedidosDbContext _dbContext;
    private readonly ILogger<AcompanhamentoPedidoConsumer> _logger;

    public AcompanhamentoPedidoConsumer(PedidosDbContext dbContext, ILogger<AcompanhamentoPedidoConsumer> logger)
    {
        _dbContext = dbContext;
        _logger = logger;
    }

    // Método genérico auxiliar
    private async Task Atualizar(Guid pedidoId, int statusId, string nomeStatus)
    {
        var pedido = await _dbContext.Pedidos.FirstOrDefaultAsync(p => p.Id == pedidoId);
        if (pedido != null)
        {
            pedido.AtualizarStatusSistema(statusId);
            await _dbContext.SaveChangesAsync();
            _logger.LogInformation($"[Pedidos] Atualizado: {pedidoId} -> {nomeStatus}");
        }
        else
        {
            _logger.LogWarning($"[Pedidos] Pedido {pedidoId} não encontrado para atualização de status.");
        }
    }

    public async Task Consume(ConsumeContext<PedidoEmPreparoEvent> context)
        => await Atualizar(context.Message.PedidoId, StatusPedido.EmPreparo, "Em Preparo");

    public async Task Consume(ConsumeContext<PedidoProntoEvent> context)
        => await Atualizar(context.Message.PedidoId, StatusPedido.Pronto, "Pronto");

    public async Task Consume(ConsumeContext<PedidoEmTransporteEvent> context)
        => await Atualizar(context.Message.PedidoId, StatusPedido.EmTransporte, "Em Transporte");

    public async Task Consume(ConsumeContext<PedidoEntregueEvent> context)
        => await Atualizar(context.Message.PedidoId, StatusPedido.Entregue, "Entregue");
}