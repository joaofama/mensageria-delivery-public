using DeliveryHub.Web.BFF.Integrations.Interfaces;
using DeliveryHub.Web.BFF.Integrations.Responses;
using DeliveryHub.Web.BFF.Services.Interfaces;

namespace DeliveryHub.Web.BFF.Services;

public class LogisticaService : ILogisticaService
{
    private readonly ILogisticaClient _logisticaClient;
    private readonly ILogger<LogisticaService> _logger;

    public LogisticaService(ILogisticaClient logisticaClient, ILogger<LogisticaService> logger)
    {
        _logisticaClient = logisticaClient;
        _logger = logger;
    }

    public async Task<LogisticaResponse?> ObterStatusEntregaAsync(Guid pedidoId)
    {
        _logger.LogInformation("BFF: Buscando informações logísticas para o pedido {PedidoId}.", pedidoId);
        return await _logisticaClient.ObterStatusEntregaAsync(pedidoId);
    }

    // Agora o Service chama diretamente as ações específicas do Client
    public async Task<bool> ColetarPedidoAsync(Guid pedidoId)
    {
        _logger.LogInformation("BFF: Iniciando coleta do pedido {PedidoId} na logística.", pedidoId);

        var sucesso = await _logisticaClient.ColetarPedido(pedidoId);

        if (!sucesso)
            _logger.LogWarning("BFF: Falha ao registrar coleta para o pedido {PedidoId}.", pedidoId);

        return sucesso;
    }

    public async Task<bool> ConfirmarEntregaAsync(Guid pedidoId)
    {
        _logger.LogInformation("BFF: Confirmando entrega final do pedido {PedidoId} na logística.", pedidoId);

        var sucesso = await _logisticaClient.ConfirmarEntrega(pedidoId);

        if (!sucesso)
            _logger.LogWarning("BFF: Falha ao confirmar entrega para o pedido {PedidoId}.", pedidoId);

        return sucesso;
    }
}