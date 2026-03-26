using DeliveryHub.Pedidos.Application.DTOs;
using DeliveryHub.Pedidos.Application.Queries;
using DeliveryHub.Pedidos.Domain.Interfaces;
using MediatR;
using Microsoft.Extensions.Logging;

namespace DeliveryHub.Pedidos.Application.Handlers;

public class ListarPedidosHandler : IRequestHandler<ListarPedidosQuery, IEnumerable<PedidoDto>>
{
    private readonly IPedidoRepository _repositorio;
    private readonly ILogger<ListarPedidosHandler> _logger;

    public ListarPedidosHandler(IPedidoRepository repositorio, ILogger<ListarPedidosHandler> logger)
    {
        _repositorio = repositorio;
        _logger = logger;
    }

    public async Task<IEnumerable<PedidoDto>> Handle(ListarPedidosQuery request, CancellationToken cancellationToken)
    {
        _logger.LogInformation("Consultando pedidos. ID: {Id}, Cliente: {Nome}, Status: {Status}",
            request.Id, request.ClienteNome, request.StatusId);

        // Repassa os 5 parâmetros para o Repositório
        var pedidos = await _repositorio.ObterPedidosFiltradosAsync(
            request.Id,          // string?
            request.ClienteNome, // string?
            request.StatusId,
            request.DataInicio,
            request.DataFim
        );

        return pedidos.Select(p => new PedidoDto(
            p.Id,
            p.ClienteNome,
            p.ValorTotal,
            p.StatusId,
            p.Status?.Descricao ?? "Status Indefinido",
            p.CriadoEm
        ));
    }
}