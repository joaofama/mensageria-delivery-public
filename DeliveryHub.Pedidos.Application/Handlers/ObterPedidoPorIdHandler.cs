using MediatR;
using DeliveryHub.Pedidos.Application.DTOs;
using DeliveryHub.Pedidos.Application.Queries;
using DeliveryHub.Pedidos.Domain.Interfaces;

namespace DeliveryHub.Pedidos.Application.Handlers;

public class ObterPedidoPorIdHandler : IRequestHandler<ObterPedidoPorIdQuery, PedidoDto?>
{
    private readonly IPedidoRepository _repository;

    public ObterPedidoPorIdHandler(IPedidoRepository repository)
    {
        _repository = repository;
    }

    public async Task<PedidoDto?> Handle(ObterPedidoPorIdQuery request, CancellationToken cancellationToken)
    {
        // O repositório já faz o .Include(p => p.Status)
        var pedido = await _repository.ObterPorIdAsync(request.Id);

        if (pedido == null) return null;

        // Mapeamento atualizado para o novo construtor do PedidoDto
        return new PedidoDto(
            pedido.Id,
            pedido.ClienteNome,
            pedido.ValorTotal,
            pedido.StatusId,                          
            pedido.Status?.Descricao ?? "Indefinido",
            pedido.CriadoEm                          
        );
    }
}