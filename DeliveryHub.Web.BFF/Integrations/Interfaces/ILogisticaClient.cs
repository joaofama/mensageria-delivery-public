using DeliveryHub.Web.BFF.Integrations.Responses;

namespace DeliveryHub.Web.BFF.Integrations.Interfaces
{
    public interface ILogisticaClient
    {
        Task<LogisticaResponse?> ObterStatusEntregaAsync(Guid pedidoId);

        Task<bool> ColetarPedido(Guid pedidoId);

        Task<bool> ConfirmarEntrega(Guid pedidoId);
    }
}
