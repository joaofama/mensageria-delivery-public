namespace DeliveryHub.Web.BFF.Services.Interfaces
{
    public interface IPagamentoService
    {
        Task<bool> ConfirmarPagamentoAsync(Guid pagamentoId);
    }
}