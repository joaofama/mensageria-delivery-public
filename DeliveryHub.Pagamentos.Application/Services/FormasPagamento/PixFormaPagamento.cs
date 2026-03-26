using DeliveryHub.Contracts.Events;
using DeliveryHub.Pagamentos.Domain.Entities;
using DeliveryHub.Pagamentos.Domain.Interfaces;
using DeliveryHub.Pagamentos.Domain.Enums;
using MassTransit;
using DeliveryHub.Contracts.Dtos;

namespace DeliveryHub.Pagamentos.Application.Services.FormasPagamento;

public class PixFormaPagamento : IFormaPagamento
{
    private readonly IPagamentoRepository _repositorio;
    private readonly IPublishEndpoint _publishEndpoint;

    public PixFormaPagamento(IPagamentoRepository repositorio, IPublishEndpoint publishEndpoint)
    {
        _repositorio = repositorio;
        _publishEndpoint = publishEndpoint;
    }

    public MetodoPagamento Metodo => MetodoPagamento.Pix;

    public async Task ProcessarAsync(Pagamento pagamento, CancellationToken ct)
    {
        // 1. Simula a aprovação do Pix
        pagamento.Aprovar();

        // 2. Persiste no banco de Pagamentos
        await _repositorio.AdicionarAsync(pagamento);

        // 3. Mapeia itens (Cozinha precisa saber o que preparar)
        var itensEvento = pagamento.Itens.Select(i => new ItemPedidoEventoDto(
            i.Nome,
            i.Quantidade,
            i.PrecoUnitario
        )).ToList();

        // 4. PUBLICAÇÃO: Agora enviamos o endereço e o nome para a Cozinha
        await _publishEndpoint.Publish(new PagamentoConfirmadoEvent(
            pagamento.PedidoId,      // ID Global do Pedido
            pagamento.NomeCliente,    // Repassando o dado
            pagamento.EnderecoEntrega, // Repassando o dado
            itensEvento               // Lista de itens
        ), ct);
    }
}