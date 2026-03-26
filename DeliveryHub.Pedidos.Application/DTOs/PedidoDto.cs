namespace DeliveryHub.Pedidos.Application.DTOs;

public record PedidoDto(
    Guid Id,
    string ClienteNome,
    decimal ValorTotal,
    int StatusId,
    string StatusNome,
    DateTime CriadoEm
);