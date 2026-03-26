using DeliveryHub.Cozinha.Application.DTOs;
using DeliveryHub.Cozinha.Domain.Interfaces;
using MediatR;

namespace DeliveryHub.Cozinha.Application.Handlers;

public record ObterFilaCozinhaQuery() : IRequest<IEnumerable<PedidoFilaDto>>;

public class ObterFilaCozinhaQueryHandler : IRequestHandler<ObterFilaCozinhaQuery, IEnumerable<PedidoFilaDto>>
{
    private readonly ICozinhaRepository _repositorio;

    public ObterFilaCozinhaQueryHandler(ICozinhaRepository repositorio)
    {
        _repositorio = repositorio;
    }

    public async Task<IEnumerable<PedidoFilaDto>> Handle(ObterFilaCozinhaQuery request, CancellationToken ct)
    {
        var pedidos = await _repositorio.ObterFilaAtivaAsync();

        return pedidos.Select(p => new PedidoFilaDto(
            p.PedidoId,
            p.NomeCliente,
            p.Status.ToString(),
            p.RecebidoEm,
            p.Itens.Select(i => new ItemFilaDto(i.Nome, i.Quantidade)).ToList() 
        ));
    }
}