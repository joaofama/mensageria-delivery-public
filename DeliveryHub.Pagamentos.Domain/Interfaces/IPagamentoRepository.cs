using DeliveryHub.Pagamentos.Domain.Entities;

namespace DeliveryHub.Pagamentos.Domain.Interfaces
{
    public interface IPagamentoRepository
    {
        // Traduzido de AddAsync para AdicionarAsync
        Task AdicionarAsync(Pagamento pagamento);

        Task<Pagamento?> ObterPorPedidoIdAsync(Guid pedidoId);

        Task AtualizarAsync(Pagamento pagamento);
    }
}