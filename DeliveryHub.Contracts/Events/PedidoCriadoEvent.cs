using DeliveryHub.Contracts.Dtos;

namespace DeliveryHub.Contracts.Events;

public record PedidoCriadoEvent(
    Guid PedidoId,
    decimal ValorTotal,
    string ClienteNome,
    int MetodoPagamento,
    string EnderecoEntrega,
    List<ItemPedidoEventoDto> Itens
);


