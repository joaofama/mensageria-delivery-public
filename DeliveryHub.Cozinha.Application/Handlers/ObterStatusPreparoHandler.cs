using DeliveryHub.Cozinha.Application.DTOs;
using DeliveryHub.Cozinha.Application.Queries;
using DeliveryHub.Cozinha.Domain.Interfaces;
using MediatR;

namespace DeliveryHub.Cozinha.Application.Handlers
{
    public class ObterStatusPreparoHandler : IRequestHandler<ObterStatusPreparoQuery, PreparoDto?>
    {
        private readonly ICozinhaRepository _repository;

        public ObterStatusPreparoHandler(ICozinhaRepository repository) => _repository = repository;

        public async Task<PreparoDto?> Handle(ObterStatusPreparoQuery request, CancellationToken ct)
        {
            var p = await _repository.ObterPorPedidoIdAsync(request.PedidoId);
            if (p == null) return null;

            return new PreparoDto(p.PedidoId, p.Status.ToString(), p.RecebidoEm, p.IniciadoEm, p.FinalizadoEm);
        }
    }
}
