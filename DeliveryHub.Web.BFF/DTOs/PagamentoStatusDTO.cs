namespace DeliveryHub.Web.BFF.DTOs;

public record PagamentoStatusDTO(
    Guid PedidoId,
    string Status, // Ex: "Aprovado"
    DateTime? DataProcessamento // <--- A data exata que você quer
);