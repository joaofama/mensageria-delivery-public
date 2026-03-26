namespace DeliveryHub.Web.BFF.DTOs;

public record PedidoDTO(
    Guid Id,
    string ClienteNome,
    decimal ValorTotal,
    string StatusNome,
    int StatusId, // <--- GARANTA QUE ESTA PROPRIEDADE EXISTE
    DateTime CriadoEm
);