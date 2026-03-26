using DeliveryHub.Web.BFF.DTOs;

namespace DeliveryHub.Web.BFF.Services.Interfaces
{
    public interface IDashboardService
    {
        Task<EntregaDetalhadaDTO?> ObterDadosConsolidadosAsync(Guid pedidoId);
    }
}