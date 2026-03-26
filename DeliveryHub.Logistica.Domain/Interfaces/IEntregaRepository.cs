using DeliveryHub.Logistica.Domain.Entities;

namespace DeliveryHub.Logistica.Domain.Interfaces;

public interface IEntregaRepository
{
    Task AdicionarAsync(Entrega entrega);
    Task<Entrega?> ObterPorIdAsync(Guid id);
    Task<Entrega?> ObterPorPedidoIdAsync(Guid pedidoId);
    Task AtualizarAsync(Entrega entrega);
}