namespace DeliveryHub.Web.BFF.DTOs;

public record EntregaDetalhadaDTO(
    Guid PedidoId,
    string Cliente,
    decimal ValorTotal,
    string StatusAtual,
    List<EtapaTimelineDTO> Timeline
);

public record EtapaTimelineDTO(
    string Descricao,
    string Status,
    DateTime? Horario,
    bool Concluido
);