using DeliveryHub.Web.BFF.Integrations.Responses;

namespace DeliveryHub.Web.BFF.Integrations.Interfaces
{
    public interface ICozinhaClient
    {
        Task<IEnumerable<CozinhaFilaResponse>> ObterFilaTrabalho();
        Task<bool> IniciarPreparo(Guid pedidoId);
        Task<bool> FinalizarPreparo(Guid pedidoId);

        Task<CozinhaResponse?> ObterStatusPreparoAsync(Guid pedidoId);
    }
}
