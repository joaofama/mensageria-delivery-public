namespace DeliveryHub.Web.BFF.Integrations.Responses;

// Adaptamos este contrato para bater com o "EntregaDto" da sua API
public record LogisticaResponse(
    Guid Id,
    Guid PedidoId,
    string Status,
    string EnderecoDestino,
    string? NomeEntregador,
    string? VeiculoEntregador,
    DateTime CriadoEm,
    DateTime? SaiuParaEntregaEm,
    DateTime? EntregueEm
);