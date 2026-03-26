namespace DeliveryHub.Logistica.Application.DTOs;

public record EntregaDto(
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