using DeliveryHub.Pedidos.Domain.Aggregates.PedidoAggregate;

namespace DeliveryHub.Pedidos.Domain.Interfaces;

public interface IPedidoRepository
{
    Task<Pedido?> ObterPorIdAsync(Guid id);
    Task AdicionarAsync(Pedido pedido);
    Task AtualizarAsync(Pedido pedido);
    Task<IEnumerable<Pedido>> ObterTodosAsync();
    Task<IEnumerable<Pedido>> ObterPedidosFiltradosAsync(string? id, string? clienteNome, int? statusId, DateTime? dataInicio, DateTime? dataFim);
    Task<IEnumerable<StatusPedido>> ListarStatusDisponiveisAsync();
}