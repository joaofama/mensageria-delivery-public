using DeliveryHub.Web.BFF.DTOs;
using DeliveryHub.Web.BFF.Integrations.Responses;

namespace DeliveryHub.Web.BFF.Integrations.Interfaces;

public interface IPedidoClient
{
    Task<PedidoResponse?> GetPedidoAsync(Guid id);
    Task<Guid?> PostPedidoAsync(CriarPedidoDTO pedido);

   
    Task<IEnumerable<PedidoResponse>> GetPedidosAsync(
            string? id,          
            string? clienteNome, 
            int? statusId,     
            DateTime? dataInicio,
            DateTime? dataFim);

    Task<IEnumerable<StatusResponseDTO>> GetStatusAsync();
}