using MediatR;
using System.Text.Json.Serialization;

namespace DeliveryHub.Pedidos.Application.Commands;

/// <summary>
/// DTO para os itens vindos da API
/// </summary>
public record ItemPedidoDto(
    [property: JsonPropertyName("produtoId")] Guid ProdutoId,
    [property: JsonPropertyName("nomeProduto")] string NomeProduto,
    [property: JsonPropertyName("precoUnitario")] decimal PrecoUnitario,
    [property: JsonPropertyName("quantidade")] int Quantidade
);

/// <summary>
/// Command para criação de pedido com mapeamento explícito de JSON
/// </summary>
public record CriarPedidoCommand(
    [property: JsonPropertyName("clienteNome")] string ClienteNome,
    [property: JsonPropertyName("enderecoEntrega")] string EnderecoEntrega,
    [property: JsonPropertyName("itens")] List<ItemPedidoDto> Itens,
    [property: JsonPropertyName("metodoPagamento")] int MetodoPagamento
) : IRequest<Guid>;