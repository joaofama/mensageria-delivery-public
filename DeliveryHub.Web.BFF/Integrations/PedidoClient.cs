using DeliveryHub.Web.BFF.DTOs;
using DeliveryHub.Web.BFF.Integrations.Interfaces;
using DeliveryHub.Web.BFF.Integrations.Responses;
using System.Globalization; // <--- Importante para formatar datas

namespace DeliveryHub.Web.BFF.Integrations;

public class PedidoClient : IPedidoClient
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<PedidoClient> _logger;

    public PedidoClient(HttpClient httpClient, ILogger<PedidoClient> logger)
    {
        _httpClient = httpClient;
        _logger = logger;
    }

    public async Task<PedidoResponse?> GetPedidoAsync(Guid id)
    {
        try
        {
            _logger.LogInformation("BFF: Iniciando busca do pedido {PedidoId} na API de Pedidos.", id);

            var response = await _httpClient.GetFromJsonAsync<PedidoResponse>($"api/pedidos/{id}");

            _logger.LogInformation("BFF: Pedido {PedidoId} recuperado com sucesso.", id);
            return response;
        }
        catch (HttpRequestException ex) when (ex.StatusCode == System.Net.HttpStatusCode.NotFound)
        {
            _logger.LogWarning("BFF: Pedido {PedidoId} não localizado (404 Not Found).", id);
            return null;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "BFF: Falha ao tentar obter detalhes do pedido {PedidoId}.", id);
            throw;
        }
    }

    public async Task<Guid?> PostPedidoAsync(CriarPedidoDTO pedido)
    {
        try
        {
            _logger.LogInformation("BFF: Enviando novo pedido para a API de Pedidos para o cliente {ClienteNome}.",
                pedido.ClienteNome);

            var response = await _httpClient.PostAsJsonAsync("api/pedidos", pedido);

            if (!response.IsSuccessStatusCode)
            {
                var erroDetalhado = await response.Content.ReadAsStringAsync();
                _logger.LogError("BFF: Erro ao criar pedido. Status: {StatusCode} - Detalhe: {Erro}",
                    response.StatusCode, erroDetalhado);
                return null;
            }

            var pedidoId = await response.Content.ReadFromJsonAsync<Guid>();
            _logger.LogInformation("BFF: Pedido registrado com sucesso. ID Gerado: {PedidoId}.", pedidoId);

            return pedidoId;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "BFF: Erro crítico de rede ou processamento ao postar novo pedido.");
            return null;
        }
    }

    // --- MÉTODO CORRIGIDO E COMPLETO ---
    public async Task<IEnumerable<PedidoResponse>> GetPedidosAsync(
            string? id,
            string? clienteNome,
            int? statusId,
            DateTime? dataInicio,
            DateTime? dataFim)
    {
        try
        {
            var queryParams = new List<string>();

            // 1. ID (Busca Parcial ou Exata)
            if (!string.IsNullOrWhiteSpace(id))
                queryParams.Add($"id={id}");

            // 2. Cliente Nome (Com Escape para espaços e caracteres especiais)
            if (!string.IsNullOrWhiteSpace(clienteNome))
                queryParams.Add($"clienteNome={Uri.EscapeDataString(clienteNome)}");

            // 3. Status
            if (statusId.HasValue)
                queryParams.Add($"statusId={statusId.Value}");

            // 4. Data Início (ISO 8601 - yyyy-MM-ddTHH:mm:ss)
            if (dataInicio.HasValue)
                queryParams.Add($"dataInicio={dataInicio.Value.ToString("s", CultureInfo.InvariantCulture)}");

            // 5. Data Fim (ISO 8601)
            if (dataFim.HasValue)
                queryParams.Add($"dataFim={dataFim.Value.ToString("s", CultureInfo.InvariantCulture)}");

            var queryString = queryParams.Any() ? "?" + string.Join("&", queryParams) : "";

            _logger.LogInformation("BFF: Chamando API de Pedidos com filtros: {QueryString}", queryString);

            var response = await _httpClient.GetFromJsonAsync<IEnumerable<PedidoResponse>>($"api/pedidos{queryString}");

            return response ?? Enumerable.Empty<PedidoResponse>();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "BFF: Falha ao listar pedidos filtrados.");
            return Enumerable.Empty<PedidoResponse>();
        }
    }

    public async Task<IEnumerable<StatusResponseDTO>> GetStatusAsync()
    {
        try
        {
            _logger.LogInformation("BFF: Buscando lista de status na API de Pedidos.");

            var response = await _httpClient.GetFromJsonAsync<IEnumerable<StatusResponseDTO>>("api/pedidos/status");

            return response ?? Enumerable.Empty<StatusResponseDTO>();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "BFF: Falha ao obter lista de status da API de Pedidos.");
            return Enumerable.Empty<StatusResponseDTO>();
        }
    }
}