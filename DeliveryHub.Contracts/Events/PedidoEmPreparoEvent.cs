namespace DeliveryHub.Contracts.Events
{
    public record PedidoEmPreparoEvent(
        Guid PedidoId,
        DateTime DataInicioPreparo
    );
}
