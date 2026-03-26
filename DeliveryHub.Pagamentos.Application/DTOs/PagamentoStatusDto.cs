namespace DeliveryHub.Pagamentos.Application.DTOs;

public record PagamentoStatusDto(
    Guid PedidoId,
    string Status,
    DateTime? DataProcessamento // <--- ADICIONADO
);