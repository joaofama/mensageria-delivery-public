using DeliveryHub.Web.BFF.Integrations.Responses;

namespace DeliveryHub.Web.BFF.Services.Interfaces
{
    public interface ILogisticaService
    {
        Task<LogisticaResponse?> ObterStatusEntregaAsync(Guid pedidoId);
        Task<bool> ColetarPedidoAsync(Guid pedidoId);

        Task<bool> ConfirmarEntregaAsync(Guid pedidoId);
    }
}