using DeliveryHub.Cozinha.Application.Commands;
using DeliveryHub.Cozinha.Domain.Interfaces;
using DeliveryHub.Contracts.Events;
using MassTransit;
using MediatR;

namespace DeliveryHub.Cozinha.Application.Handlers
{
    public class FinalizarPreparoCommandHandler : IRequestHandler<FinalizarPreparoCommand, bool>
    {
        private readonly ICozinhaRepository _repositorio;
        private readonly IPublishEndpoint _publishEndpoint;

        public FinalizarPreparoCommandHandler(ICozinhaRepository repositorio, IPublishEndpoint publishEndpoint)
        {
            _repositorio = repositorio;
            _publishEndpoint = publishEndpoint;
        }

        public async Task<bool> Handle(FinalizarPreparoCommand request, CancellationToken ct)
        {
            // 1. AJUSTE: Buscar pelo PedidoId (Global) e não pelo Id (Interno)
            // Se o seu repositório não tem esse método, você precisará criá-lo.
            var pedido = await _repositorio.ObterPorPedidoIdAsync(request.PedidoInternoId);

            if (pedido == null) return false;

            // 2. Transição de status
            pedido.FinalizarPreparo();

            // 3. Persistência
            await _repositorio.AtualizarAsync(pedido);

            // 4. PUBLICAÇÃO DO EVENTO (Usando os dados reais da entidade)
            await _publishEndpoint.Publish(new PedidoProntoEvent
            {
                // MUITO IMPORTANTE: Enviar o PedidoId Global para a Logística se localizar
                PedidoId = pedido.PedidoId,

                // Agora pegamos os dados que você salvou quando o pedido chegou na cozinha
                EnderecoEntrega = pedido.EnderecoEntrega ?? "Endereço não informado",
                NomeCliente = pedido.NomeCliente ?? "Cliente não identificado",
                FinalizadoEm = DateTime.UtcNow
            }, ct);

            return true;
        }
    }
}