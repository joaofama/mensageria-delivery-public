using MediatR;

namespace DeliveryHub.Pagamentos.Application.Commands
{
    public record ConfirmarPagamentoCommand(Guid PedidoId, string TransacaoId) : IRequest<bool>;
}
