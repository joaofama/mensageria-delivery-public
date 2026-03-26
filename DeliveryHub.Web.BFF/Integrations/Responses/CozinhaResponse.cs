namespace DeliveryHub.Web.BFF.Integrations.Responses;

public record CozinhaResponse(
    Guid PedidoId,
    string Status,
    DateTime RecebidoEm,
    DateTime? IniciadoEm,   // Este é o campo que você já tem na Entidade
    DateTime? FinalizadoEm
);