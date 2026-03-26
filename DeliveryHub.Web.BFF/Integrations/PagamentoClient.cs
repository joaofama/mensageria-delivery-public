using DeliveryHub.Web.BFF.DTOs;
using DeliveryHub.Web.BFF.Integrations.Interfaces;
using System.Text.Json;

namespace DeliveryHub.Web.BFF.Integrations
{
    public class PagamentoClient : IPagamentoClient
    {
        private readonly HttpClient _httpClient;
        private readonly ILogger<PagamentoClient> _logger;

        public PagamentoClient(HttpClient httpClient, ILogger<PagamentoClient> logger)
        {
            _httpClient = httpClient;
            _logger = logger;
        }

        public async Task<bool> ConfirmarPagamento(Guid pagamentoId)
        {
            try
            {
                _logger.LogInformation("BFF: Solicitando confirmação de pagamento para o ID {PagamentoId}.", pagamentoId);

                // Enviamos um objeto vazio conforme o padrão da sua API
                var response = await _httpClient.PostAsJsonAsync($"/api/pagamentos/{pagamentoId}/confirmar", new { });

                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogWarning("BFF: Falha ao confirmar pagamento {PagamentoId}. Status Code: {StatusCode}",
                        pagamentoId, response.StatusCode);
                    return false;
                }

                _logger.LogInformation("BFF: Pagamento {PagamentoId} confirmado com sucesso na API de origem.", pagamentoId);
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "BFF: Erro crítico ao tentar confirmar o pagamento {PagamentoId}.", pagamentoId);
                return false;
            }
        }

        public async Task<PagamentoStatusDTO?> ObterStatusAsync(Guid pedidoId)
        {
            try
            {
                // Ajuste a rota para bater no seu controller de Pagamentos
                var response = await _httpClient.GetAsync($"/api/pagamentos/{pedidoId}/status");

                if (!response.IsSuccessStatusCode) return null;

                var content = await response.Content.ReadAsStringAsync();
                var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };

                return JsonSerializer.Deserialize<PagamentoStatusDTO>(content, options);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao buscar pagamento do pedido {Id}", pedidoId);
                return null; // Fallback: retorna nulo para não quebrar a tela inteira
            }
        }
    }
}