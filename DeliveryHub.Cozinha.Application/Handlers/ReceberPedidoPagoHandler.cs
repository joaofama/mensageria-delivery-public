using DeliveryHub.Cozinha.Application.Commands;
using DeliveryHub.Cozinha.Domain.Entities;
using DeliveryHub.Cozinha.Domain.Interfaces;
using MediatR;
using Microsoft.Extensions.Logging;

namespace DeliveryHub.Cozinha.Application.Handlers;

public class ReceberPedidoPagoHandler : IRequestHandler<ReceberPedidoPagoCommand, bool>
{
    private readonly ICozinhaRepository _repositorio;
    private readonly ILogger<ReceberPedidoPagoHandler> _logger;

    public ReceberPedidoPagoHandler(
        ICozinhaRepository repositorio,
        ILogger<ReceberPedidoPagoHandler> logger)
    {
        _repositorio = repositorio;
        _logger = logger;
    }

    public async Task<bool> Handle(ReceberPedidoPagoCommand request, CancellationToken ct)
    {
        _logger.LogInformation("Processando novo pedido para cozinha. PedidoId: {PedidoId}", request.PedidoId);

        // 1. Mapear os DTOs do comando para a entidade de domínio ItemPedidoCozinha
        var itensCozinha = request.Itens
            .Select(i => new ItemPedidoCozinha(i.Nome, i.Quantidade))
            .ToList();

        // 2. Criar a raiz do agregado PedidoCozinha com os novos campos de entrega
        // Note que agora passamos NomeCliente e EnderecoEntrega para o construtor
        var novoPedido = new PedidoCozinha(
            request.PedidoId,
            request.NomeCliente,
            request.EnderecoEntrega,
            itensCozinha
        );

        // 3. Persistir no banco de dados da Cozinha
        await _repositorio.AdicionarAsync(novoPedido);

        _logger.LogInformation("Pedido {PedidoId} para o cliente {Cliente} adicionado à fila de preparo.",
            request.PedidoId, request.NomeCliente);

        return true;
    }
}