using DeliveryHub.Web.BFF.DTOs;
using DeliveryHub.Web.BFF.Integrations.Interfaces;
using DeliveryHub.Web.BFF.Integrations.Responses;
using DeliveryHub.Web.BFF.Services.Interfaces;

namespace DeliveryHub.Web.BFF.Services
{
    public class PedidoService : IPedidoService
    {
        private readonly IPedidoClient _pedidoClient;
        private readonly ILogger<PedidoService> _logger;

        public PedidoService(IPedidoClient pedidoClient, ILogger<PedidoService> logger)
        {
            _pedidoClient = pedidoClient;
            _logger = logger;
        }

        public async Task<Guid?> CriarPedidoAsync(CriarPedidoDTO pedido)
        {
            _logger.LogInformation("BFF: Iniciando processo de criação de pedido para o cliente {ClienteNome}.", pedido.ClienteNome);
            return await _pedidoClient.PostPedidoAsync(pedido);
        }

        public async Task<IEnumerable<PedidoResponse>> ListarPedidosAsync(string? id, string? clienteNome, int? statusId, DateTime? dataInicio, DateTime? dataFim)
        {
            _logger.LogInformation("BFF: Buscando lista de pedidos filtrados via API de Pedidos.");
            return await _pedidoClient.GetPedidosAsync(id, clienteNome, statusId, dataInicio, dataFim);
        }

        public async Task<IEnumerable<StatusResponseDTO>> ListarStatusDisponiveisAsync()
        {
            _logger.LogInformation("BFF: Buscando lista de status via API de Pedidos.");           
            return await _pedidoClient.GetStatusAsync();
        }
    }
}