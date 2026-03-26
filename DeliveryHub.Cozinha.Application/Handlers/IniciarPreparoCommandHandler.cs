using DeliveryHub.Contracts.Events;
using DeliveryHub.Cozinha.Application.Commands;
using DeliveryHub.Cozinha.Domain.Interfaces;
using MassTransit;
using MediatR;

namespace DeliveryHub.Cozinha.Application.Handlers;

public class IniciarPreparoCommandHandler : IRequestHandler<IniciarPreparoCommand, bool>
{
    private readonly ICozinhaRepository _repositorio;
    private readonly IPublishEndpoint _publishEndpoint; // <--- Adicionado

    public IniciarPreparoCommandHandler(ICozinhaRepository repositorio, IPublishEndpoint publishEndpoint)
    {
        _repositorio = repositorio;
        _publishEndpoint = publishEndpoint;
    }

    public async Task<bool> Handle(IniciarPreparoCommand request, CancellationToken ct)
    {
        var pedido = await _repositorio.ObterPorPedidoIdAsync(request.PedidoInternoId);
        if (pedido == null) return false;

        pedido.IniciarPreparo();
        await _repositorio.AtualizarAsync(pedido);

        // AVISA O MUNDO QUE COMEÇOU
        await _publishEndpoint.Publish(new PedidoEmPreparoEvent(pedido.PedidoId, DateTime.UtcNow), ct);

        return true;
    }
}