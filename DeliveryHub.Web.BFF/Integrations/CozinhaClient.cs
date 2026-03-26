using DeliveryHub.Web.BFF.Integrations.Interfaces;
using DeliveryHub.Web.BFF.Integrations.Responses;

namespace DeliveryHub.Web.BFF.Integrations
{
    public class CozinhaClient : ICozinhaClient
    {
        private readonly HttpClient _httpClient;
        private readonly ILogger<CozinhaClient> _logger;

        public CozinhaClient(HttpClient httpClient, ILogger<CozinhaClient> logger)
        {
            _httpClient = httpClient;
            _logger = logger;
        }

        public async Task<IEnumerable<CozinhaFilaResponse>> ObterFilaTrabalho()
        {
            try
            {
                _logger.LogInformation("BFF: Solicitando fila de trabalho à API de Cozinha.");
                // Rota corrigida: api/cozinha/pedidos/fila
                var response = await _httpClient.GetFromJsonAsync<IEnumerable<CozinhaFilaResponse>>("api/cozinha/pedidos/fila");
                return response ?? Enumerable.Empty<CozinhaFilaResponse>();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "BFF: Erro ao obter fila de trabalho da cozinha.");
                return Enumerable.Empty<CozinhaFilaResponse>();
            }
        }

        public async Task<bool> IniciarPreparo(Guid pedidoId)
        {
            _logger.LogInformation("BFF: Solicitando início de preparo (POST) para o pedido {PedidoId}.", pedidoId);

            // ALTERADO PARA POSTASYNC
            var response = await _httpClient.PostAsync($"api/cozinha/pedidos/{pedidoId}/iniciar", null);

            if (!response.IsSuccessStatusCode)
            {
                _logger.LogWarning("BFF: Falha ao iniciar preparo. Status: {StatusCode}", response.StatusCode);
                return false;
            }

            return true;
        }

        public async Task<bool> FinalizarPreparo(Guid pedidoId)
        {
            _logger.LogInformation("BFF: Solicitando finalização de preparo (POST) para o pedido {PedidoId}.", pedidoId);

            // ALTERADO PARA POSTASYNC
            var response = await _httpClient.PostAsync($"api/cozinha/pedidos/{pedidoId}/finalizar", null);

            if (!response.IsSuccessStatusCode)
            {
                _logger.LogWarning("BFF: Falha ao finalizar preparo. Status: {StatusCode}", response.StatusCode);
                return false;
            }

            return true;
        }

        public async Task<CozinhaResponse?> ObterStatusPreparoAsync(Guid pedidoId)
        {
            try
            {
                _logger.LogInformation("BFF: Consultando status de preparo na Cozinha para o pedido {PedidoId}.", pedidoId);

                // Faz o GET para a API de Cozinha
                var response = await _httpClient.GetFromJsonAsync<CozinhaResponse>($"api/cozinha/pedidos/{pedidoId}");

                return response;
            }
            catch (HttpRequestException ex) when (ex.StatusCode == System.Net.HttpStatusCode.NotFound)
            {
                _logger.LogWarning("BFF: Pedido {PedidoId} não encontrado na Cozinha.", pedidoId);
                return null;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "BFF: Erro ao consultar status de preparo para o pedido {PedidoId}.", pedidoId);
                return null;
            }
        }
    }
}