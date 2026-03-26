namespace DeliveryHub.Contracts.Events
{
    public record PedidoEntregueEvent(Guid PedidoId, DateTime DataEntrega);
}
