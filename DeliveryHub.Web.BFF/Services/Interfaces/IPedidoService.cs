using DeliveryHub.Web.BFF.DTOs;
using DeliveryHub.Web.BFF.Integrations.Responses;

namespace DeliveryHub.Web.BFF.Services.Interfaces
{
    public interface IPedidoService
    {
        Task<Guid?> CriarPedidoAsync(CriarPedidoDTO pedido);

        // Atualizado: agora aceita StatusId (int) e o intervalo de datas
        Task<IEnumerable<PedidoResponse>> ListarPedidosAsync(
                    string? id,
                    string? clienteNome,
                    int? statusId,
                    DateTime? dataInicio,
                    DateTime? dataFim);

        // Novo método para o dicionário de status
        Task<IEnumerable<StatusResponseDTO>> ListarStatusDisponiveisAsync();
    }
}