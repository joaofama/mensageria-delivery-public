using DeliveryHub.Web.BFF.DTOs;
using DeliveryHub.Web.BFF.Integrations.Interfaces;
using DeliveryHub.Web.BFF.Services.Interfaces;

namespace DeliveryHub.Web.BFF.Services;

public class DashboardService : IDashboardService
{
    private readonly IPedidoClient _pedidoClient;
    private readonly ILogisticaClient _logisticaClient;
    private readonly ICozinhaClient _cozinhaClient;
    private readonly IPagamentoClient _pagamentoClient; // <--- NOVA FONTE
    private readonly ILogger<DashboardService> _logger;

    public DashboardService(
        IPedidoClient pedidoClient,
        ILogisticaClient logisticaClient,
        ICozinhaClient cozinhaClient,
        IPagamentoClient pagamentoClient, // <--- INJEÇÃO
        ILogger<DashboardService> logger)
    {
        _pedidoClient = pedidoClient;
        _logisticaClient = logisticaClient;
        _cozinhaClient = cozinhaClient;
        _pagamentoClient = pagamentoClient;
        _logger = logger;
    }

    public async Task<EntregaDetalhadaDTO?> ObterDadosConsolidadosAsync(Guid pedidoId)
    {
        // 1. Busca dados nas 4 fontes em PARALELO (Performance)
        var taskPedido = _pedidoClient.GetPedidoAsync(pedidoId);
        var taskLogistica = _logisticaClient.ObterStatusEntregaAsync(pedidoId);
        var taskCozinha = _cozinhaClient.ObterStatusPreparoAsync(pedidoId);
        var taskPagamento = _pagamentoClient.ObterStatusAsync(pedidoId); // <--- BUSCA

        // Espera todos terminarem
        await Task.WhenAll(taskPedido, taskLogistica, taskCozinha, taskPagamento);

        var pedido = taskPedido.Result;
        var logistica = taskLogistica.Result;
        var cozinha = taskCozinha.Result;
        var pagamento = taskPagamento.Result; // <--- RESULTADO

        if (pedido == null) return null;

        // ====================================================================
        // 2. LÓGICA DE STATUS COM DADOS REAIS
        // ====================================================================

        // Lógica de Pagamento:
        // Prioridade 1: O serviço de Pagamentos diz que está "Aprovado"
        // Prioridade 2: Fallback se o serviço falhar mas o pedido já andou (StatusId >= 3)
        bool isPago = (pagamento?.Status?.Equals("Aprovado", StringComparison.OrdinalIgnoreCase) ?? false)
                      || pedido.StatusId >= 3;

        // Data do Pagamento:
        // Se temos o dado real do microsserviço, usamos ele.
        // Se não, e estiver pago, usamos a data de criação do pedido como aproximação.
        DateTime? dataPagamentoReal = pagamento?.DataProcessamento ?? (isPago ? pedido.CriadoEm : null);

        bool isEmPreparo = cozinha?.IniciadoEm != null;

        // Consideramos pronto na cozinha se tiver data de fim OU se já existir registro na logística
        bool isProntoNaCozinha = (cozinha?.FinalizadoEm != null) || (logistica != null);

        bool isNaLogistica = logistica != null;
        bool isEmTransito = logistica?.SaiuParaEntregaEm != null;
        bool isEntregue = logistica?.EntregueEm != null;

        var timeline = new List<EtapaTimelineDTO>
        {
            // 1. Etapa de Pedido
            new EtapaTimelineDTO(
                "Pedido Realizado",
                "Concluído",
                pedido.CriadoEm,
                true),

            // 2. Etapa de Pagamento (COM DADO REAL)
            new EtapaTimelineDTO(
                "Pagamento Confirmado",
                isPago ? "Concluído" : "Pendente",
                dataPagamentoReal, // <--- Aqui entra a data exata do banco de Pagamentos
                isPago),

            // 3. Etapa de Cozinha - INÍCIO
            new EtapaTimelineDTO(
                "Início do Preparo",
                isEmPreparo ? "Concluído" : "Aguardando",
                cozinha?.IniciadoEm,
                isEmPreparo),

            // 4. Etapa de Cozinha - PRONTO
            new EtapaTimelineDTO(
                "Pronto na Cozinha",
                isProntoNaCozinha ? "Concluído" : "Pendente",
                cozinha?.FinalizadoEm ?? logistica?.CriadoEm,
                isProntoNaCozinha),

            // 5. Etapa de Transporte
            new EtapaTimelineDTO(
                "Coletado pelo Entregador",
                isEmTransito ? "Em Trânsito" : "Pendente",
                logistica?.SaiuParaEntregaEm,
                isEmTransito),

            // 6. Etapa de Entrega
            new EtapaTimelineDTO(
                "Entrega Finalizada",
                isEntregue ? "Concluído" : "Pendente",
                logistica?.EntregueEm,
                isEntregue)
        };

        return new EntregaDetalhadaDTO(
            pedido.Id,
            pedido.ClienteNome,
            pedido.ValorTotal,
            // Prioridade de exibição do Status Texto
            logistica?.Status ?? (isEmPreparo ? "Em Preparo" : pedido.StatusNome),
            timeline
        );
    }
}