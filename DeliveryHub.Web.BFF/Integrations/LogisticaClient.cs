using DeliveryHub.Web.BFF.Integrations.Interfaces;
using DeliveryHub.Web.BFF.Integrations.Responses;

namespace DeliveryHub.Web.BFF.Integrations;

public class LogisticaClient : ILogisticaClient
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<LogisticaClient> _logger;

    public LogisticaClient(HttpClient httpClient, ILogger<LogisticaClient> logger)
    {
        _httpClient = httpClient;
        _logger = logger;
    }

    public async Task<LogisticaResponse?> ObterStatusEntregaAsync(Guid pedidoId)
    {
        try
        {
            var response = await _httpClient.GetFromJsonAsync<LogisticaResponse>($"api/entregas/{pedidoId}");
            return response;
        }
        catch (HttpRequestException ex) when (ex.StatusCode == System.Net.HttpStatusCode.NotFound)
        {
            _logger.LogInformation("BFF: Entrega ainda não localizada para o pedido {PedidoId} (404 Not Found).", pedidoId);
            return null;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "BFF: Erro inesperado ao consultar logística do pedido {PedidoId}.", pedidoId);
            throw;
        }
    }

    public async Task<bool> ColetarPedido(Guid pedidoId)
    {     
        var response = await _httpClient.PostAsync($"api/entregas/{pedidoId}/coletar", null);

        if (!response.IsSuccessStatusCode)
        {
            var erro = await response.Content.ReadAsStringAsync();
            _logger.LogError("Erro ao coletar pedido {Id}: {Erro}", pedidoId, erro);
            return false;
        }
        return true;
    }

    public async Task<bool> ConfirmarEntrega(Guid pedidoId)
    {
        var response = await _httpClient.PostAsync($"api/entregas/{pedidoId}/confirmar", null);

        if (!response.IsSuccessStatusCode)
        {
            var erro = await response.Content.ReadAsStringAsync();
            _logger.LogError("Erro ao confirmar entrega {Id}: {Erro}", pedidoId, erro);
            return false;
        }
        return true;
    }
}