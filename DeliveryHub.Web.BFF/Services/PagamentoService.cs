using DeliveryHub.Web.BFF.Integrations.Interfaces;
using DeliveryHub.Web.BFF.Services.Interfaces;

namespace DeliveryHub.Web.BFF.Services;

public class PagamentoService : IPagamentoService
{
    private readonly IPagamentoClient _pagamentoClient;
    private readonly ILogger<PagamentoService> _logger;

    public PagamentoService(IPagamentoClient pagamentoClient, ILogger<PagamentoService> logger)
    {
        _pagamentoClient = pagamentoClient;
        _logger = logger;
    }

    public async Task<bool> ConfirmarPagamentoAsync(Guid pagamentoId)
    {
        _logger.LogInformation("BFF: Iniciando fluxo de confirmação para o pagamento {PagamentoId}.", pagamentoId);

        var sucesso = await _pagamentoClient.ConfirmarPagamento(pagamentoId);

        if (!sucesso)
        {
            _logger.LogWarning("BFF: A confirmação do pagamento {PagamentoId} falhou no microsserviço.", pagamentoId);
            return false;
        }

        _logger.LogInformation("BFF: Pagamento {PagamentoId} confirmado com sucesso.", pagamentoId);
        return true;
    }
}