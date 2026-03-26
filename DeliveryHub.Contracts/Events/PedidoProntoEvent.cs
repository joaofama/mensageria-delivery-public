namespace DeliveryHub.Contracts.Events;

public record PedidoProntoEvent
{
    public Guid PedidoId { get; init; }
    public string EnderecoEntrega { get; init; } = string.Empty;
    public string NomeCliente { get; init; } = string.Empty;

    // ADICIONE ESTA LINHA:
    public DateTime FinalizadoEm { get; init; } = DateTime.UtcNow;
}