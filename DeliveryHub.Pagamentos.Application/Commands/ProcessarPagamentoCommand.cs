namespace DeliveryHub.Pagamentos.Application.Commands;

public record ProcessarPagamentoCommand(
    Guid PedidoId,
    decimal ValorTotal,
    string ClienteNome,      // Adicionado
    string EnderecoEntrega,  // Adicionado
    int MetodoPagamento,
    List<ItemPagamentoDto> Itens
) : MediatR.IRequest<bool>;

public record ItemPagamentoDto(string Nome, int Quantidade, decimal PrecoUnitario);