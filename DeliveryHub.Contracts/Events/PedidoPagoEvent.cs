using DeliveryHub.Contracts.Dtos;

namespace DeliveryHub.Contracts.Events;

public record PedidoPagoEvent(
    Guid PedidoId,
    DateTime DataPagamento,
    string NomeCliente,
    string EnderecoEntrega,
    List<ItemPedidoEventoDto> Itens
);