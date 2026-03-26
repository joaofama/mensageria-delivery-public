using DeliveryHub.Contracts.Dtos;
using DeliveryHub.Contracts.Events;
using DeliveryHub.Pedidos.Application.Commands;
using DeliveryHub.Pedidos.Domain.Aggregates.PedidoAggregate;
using DeliveryHub.Pedidos.Domain.Interfaces;
using MassTransit;
using MediatR;
using Microsoft.Extensions.Logging;

namespace DeliveryHub.Pedidos.Application.Handlers;

public class CriarPedidoHandler : IRequestHandler<CriarPedidoCommand, Guid>
{
    private readonly IPedidoRepository _repositorio;
    private readonly IPublishEndpoint _publishEndpoint;
    private readonly ILogger<CriarPedidoHandler> _logger;

    public CriarPedidoHandler(
        IPedidoRepository repositorio,
        IPublishEndpoint publishEndpoint,
        ILogger<CriarPedidoHandler> logger)
    {
        _repositorio = repositorio;
        _publishEndpoint = publishEndpoint;
        _logger = logger;
    }

    public async Task<Guid> Handle(CriarPedidoCommand request, CancellationToken cancellationToken)
    {
        try
        {
            _logger.LogInformation("Criando novo pedido para o cliente: {Cliente}", request.ClienteNome);

            // =================================================================================
            // 1. CORREÇÃO: Criar a Entidade de Domínio passando os 3 argumentos obrigatórios
            // =================================================================================
            var pedido = new Pedido(
                request.ClienteNome,
                request.EnderecoEntrega,   // <-- Agora passamos o endereço vindo da API
                request.MetodoPagamento    // <-- Agora passamos o método de pagamento
            );

            // Adiciona os itens ao agregado
            foreach (var item in request.Itens)
            {
                pedido.AdicionarItem(item.ProdutoId, item.NomeProduto, item.PrecoUnitario, item.Quantidade);
            }

            // 2. Persistência local (Banco DeliveryHub_Pedidos)
            // O EF Core agora saberá mapear Endereco e Pagamento graças ao DbContext atualizado
            await _repositorio.AdicionarAsync(pedido);

            // 3. [MAPEAMENTO] Transforma os itens para o contrato do evento de integração
            var itensEvento = pedido.Itens.Select(i => new ItemPedidoEventoDto(
                i.NomeProduto,
                i.Quantidade,
                i.PrecoUnitario
            )).ToList();

            // 4. PUBLICAÇÃO DO EVENTO (RabbitMQ)
            // Envia os dados para Cozinha e Logística
            await _publishEndpoint.Publish(new PedidoCriadoEvent(
                pedido.Id,
                pedido.ValorTotal,
                pedido.ClienteNome,
                request.MetodoPagamento,
                request.EnderecoEntrega,
                itensEvento
            ), cancellationToken);

            _logger.LogInformation("Pedido {PedidoId} publicado com sucesso para endereço: {Endereco}",
                pedido.Id, request.EnderecoEntrega);

            return pedido.Id;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Falha ao criar o pedido.");
            throw; // 'throw' puro mantém o Stack Trace original para facilitar o debug
        }
    }
}