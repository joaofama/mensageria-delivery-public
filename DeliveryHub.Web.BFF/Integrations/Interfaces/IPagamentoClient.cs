using DeliveryHub.Web.BFF.DTOs;

namespace DeliveryHub.Web.BFF.Integrations.Interfaces
{
    public interface IPagamentoClient
    {
        Task<bool> ConfirmarPagamento(Guid pagamentoId);
        Task<PagamentoStatusDTO?> ObterStatusAsync(Guid pedidoId);
    }
}
