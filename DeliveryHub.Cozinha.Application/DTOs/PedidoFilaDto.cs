namespace DeliveryHub.Cozinha.Application.DTOs;
public record PedidoFilaDto(
    Guid PedidoId,
    string Cliente,
    string Status,
    DateTime RecebidoEm,
    List<ItemFilaDto> Itens // Agora o chef sabe o que fazer!
);