namespace DeliveryHub.Contracts.Events;

public record PagamentoAprovadoEvent
{
    public Guid PedidoId { get; init; }
    public DateTime AprovadoEm { get; init; } = DateTime.UtcNow;
}