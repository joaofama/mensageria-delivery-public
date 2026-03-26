using DeliveryHub.Contracts.Dtos;
using DeliveryHub.Contracts.Events;
using DeliveryHub.Pagamentos.Application.Commands;
using DeliveryHub.Pagamentos.Domain.Interfaces;
using MassTransit;
using MediatR;

namespace DeliveryHub.Pagamentos.Application.Handlers
{
    public class ConfirmarPagamentoCommandHandler : IRequestHandler<ConfirmarPagamentoCommand, bool>
    {
        private readonly IPagamentoRepository _repositorio;
        private readonly IPublishEndpoint _publishEndpoint;

        public ConfirmarPagamentoCommandHandler(IPagamentoRepository repositorio, IPublishEndpoint publishEndpoint)
        {
            _repositorio = repositorio;
            _publishEndpoint = publishEndpoint;
        }

        public async Task<bool> Handle(ConfirmarPagamentoCommand request, CancellationToken ct)
        {
            // Precisamos garantir que o repositório traga os Itens (Include)
            var pagamento = await _repositorio.ObterPorPedidoIdAsync(request.PedidoId);

            if (pagamento == null) return false;

            // 1. Atualiza Status no Banco Local
            pagamento.Aprovar();
            await _repositorio.AtualizarAsync(pagamento);

            // 2. Mapeia os itens do Domínio para o Evento
            var itensEvento = pagamento.Itens.Select(i => new ItemPedidoEventoDto(
                i.Nome,
                i.Quantidade,
                i.PrecoUnitario
            )).ToList();

            // 3. PUBLISH: Envia o evento CORRETO que o Pedido/Cozinha esperam
            await _publishEndpoint.Publish(new PagamentoConfirmadoEvent(
                pagamento.PedidoId,
                pagamento.NomeCliente,
                pagamento.EnderecoEntrega,
                itensEvento
            ), ct);

            return true;
        }
    }
}