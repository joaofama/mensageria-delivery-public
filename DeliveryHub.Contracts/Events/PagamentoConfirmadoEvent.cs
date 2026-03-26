using DeliveryHub.Contracts.Dtos;

namespace DeliveryHub.Contracts.Events;
public record PagamentoConfirmadoEvent(
    Guid PedidoId,
    string NomeCliente,      
    string EnderecoEntrega,
    List<ItemPedidoEventoDto> Itens
);