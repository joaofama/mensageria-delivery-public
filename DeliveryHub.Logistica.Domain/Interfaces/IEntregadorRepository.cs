using DeliveryHub.Logistica.Domain.Entities;

namespace DeliveryHub.Logistica.Domain.Interfaces;

public interface IEntregadorRepository
{
    Task<Entregador?> ObterPorIdAsync(Guid id);
    Task<IEnumerable<Entregador>> ObterTodosDisponiveisAsync();

    // O "Match" para a alocação automática (FirstOrDefault)
    Task<Entregador?> ObterPrimeiroDisponivelAsync();

    Task AtualizarAsync(Entregador entregador);
}