using DeliveryHub.Cozinha.Domain.Entities;

namespace DeliveryHub.Cozinha.Domain.Interfaces;

public interface ICozinhaRepository
{
    Task AdicionarAsync(PedidoCozinha pedido);
    Task AtualizarAsync(PedidoCozinha pedido);
    Task<PedidoCozinha?> ObterPorIdAsync(Guid id);
    Task<PedidoCozinha?> ObterPorPedidoIdAsync(Guid pedidoId);
    Task<IEnumerable<PedidoCozinha>> ObterFilaAtivaAsync();
}