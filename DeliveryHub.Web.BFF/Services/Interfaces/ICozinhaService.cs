using DeliveryHub.Web.BFF.Integrations.Responses;

namespace DeliveryHub.Web.BFF.Services.Interfaces
{
    public interface ICozinhaService
    {
        Task<IEnumerable<CozinhaFilaResponse>> ObterFilaTrabalhoAsync();
        Task<bool> IniciarPreparoAsync(Guid pedidoId);
        Task<bool> FinalizarPreparoAsync(Guid pedidoId);
    }
}