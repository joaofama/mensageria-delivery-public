namespace DeliveryHub.Web.BFF.DTOs
{
    public record PedidoResumoDTO(
        Guid PedidoId,
        string Cliente,
        decimal ValorTotal,
        string Status,
        DateTime DataCriacao
    );
}
