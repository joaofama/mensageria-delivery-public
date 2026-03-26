namespace DeliveryHub.Cozinha.Application.DTOs
{
    public record PreparoDto(
        Guid PedidoId,
        string Status,
        DateTime RecebidoEm,
        DateTime? IniciadoEm,
        DateTime? FinalizadoEm
    );
}
