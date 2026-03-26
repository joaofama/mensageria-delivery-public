using MediatR;

namespace DeliveryHub.Cozinha.Application.Commands;

public record ItemPedidoCozinhaDto(string Nome, int Quantidade);

public record ReceberPedidoPagoCommand(
    Guid PedidoId,
    string NomeCliente,      // Obrigatório para a Logística posterior
    string EnderecoEntrega,  // Obrigatório para a Logística posterior
    List<ItemPedidoCozinhaDto> Itens
) : IRequest<bool>;