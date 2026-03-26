using DeliveryHub.Pedidos.Application.Commands;
using DeliveryHub.Pedidos.Domain.Interfaces;
using DeliveryHub.Contracts.Events;
using MassTransit;
using MediatR;
using DeliveryHub.Contracts.Dtos;

namespace DeliveryHub.Pedidos.Application.Handlers;

public class AtualizarStatusPedidoPagoHandler : IRequestHandler<AtualizarStatusPedidoPagoCommand, bool>
{
    private readonly IPedidoRepository _repository;
    private readonly IPublishEndpoint _publishEndpoint;

    public AtualizarStatusPedidoPagoHandler(IPedidoRepository repository, IPublishEndpoint publishEndpoint)
    {
        _repository = repository;
        _publishEndpoint = publishEndpoint;
    }

    public async Task<bool> Handle(AtualizarStatusPedidoPagoCommand request, CancellationToken cancellationToken)
    {
        // O Repositório DEVE usar .Include(p => p.Itens) aqui
        var pedido = await _repository.ObterPorIdAsync(request.PedidoId);

        if (pedido == null) return false;

        // 1. Atualiza Status
        pedido.MarcarComoPago();
        await _repository.AtualizarAsync(pedido);

        // 2. Prepara os dados para o evento (Cozinha)
        var itensEvento = pedido.Itens.Select(i => new ItemPedidoEventoDto(
            i.NomeProduto, // Assumindo que na entidade PedidoItem chama-se NomeProduto
            i.Quantidade,
            i.PrecoUnitario
        )).ToList();

        // 3. PUBLISH: Envia o pacote completo
        await _publishEndpoint.Publish(new PedidoPagoEvent(
            pedido.Id,
            DateTime.UtcNow,
            pedido.ClienteNome,
            pedido.EnderecoEntrega,
            itensEvento
        ), cancellationToken);

        return true;
    }
}