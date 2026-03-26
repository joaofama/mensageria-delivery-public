using DeliveryHub.Contracts.Events;
using DeliveryHub.Pagamentos.Domain.Entities;
using DeliveryHub.Pagamentos.Domain.Interfaces;
using DeliveryHub.Pagamentos.Domain.Enums;
using MassTransit;
using DeliveryHub.Contracts.Dtos;

namespace DeliveryHub.Pagamentos.Application.Services.FormasPagamento;

public class CartaoCreditoFormaPagamento : IFormaPagamento
{
    private readonly IPagamentoRepository _repositorio;
    private readonly IPublishEndpoint _publishEndpoint;

    public CartaoCreditoFormaPagamento(
        IPagamentoRepository repositorio,
        IPublishEndpoint publishEndpoint)
    {
        _repositorio = repositorio;
        _publishEndpoint = publishEndpoint;
    }

    public MetodoPagamento Metodo => MetodoPagamento.CartaoCredito;

    public async Task ProcessarAsync(Pagamento pagamento, CancellationToken ct)
    {
        // 1. Lógica de Domínio: Aprova o pagamento
        pagamento.Aprovar();

        // 2. Persistência: Salva o estado atualizado no banco de Pagamentos
        await _repositorio.AdicionarAsync(pagamento);

        // 3. Mapeamento: Converte os itens da entidade para o DTO do Contrato
        // Nota: O nome correto é ItemPedidoEventoDto
        var itensEvento = pagamento.Itens.Select(i => new ItemPedidoEventoDto(
            i.Nome,
            i.Quantidade,
            i.PrecoUnitario // Certifique-se que sua entidade PagamentoItem tem este campo
        )).ToList();

        // 4. PUBLICAÇÃO: Enviando o evento com o novo contrato de entrega
        await _publishEndpoint.Publish(new PagamentoConfirmadoEvent(
            pagamento.PedidoId,      // Arg 1: Guid PedidoId
            pagamento.NomeCliente,    // Arg 2: string NomeCliente (Era o erro de Guid)
            pagamento.EnderecoEntrega, // Arg 3: string EnderecoEntrega (Era o erro de DateTime)
            itensEvento               // Arg 4: List<ItemPedidoEventoDto>
        ), ct);
    }
}