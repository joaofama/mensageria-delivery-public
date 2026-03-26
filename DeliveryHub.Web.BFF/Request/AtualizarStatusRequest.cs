namespace DeliveryHub.Web.BFF.Request
{
    public record AtualizarStatusRequest(Guid PedidoId, int NovoStatus);
}
