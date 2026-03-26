using DeliveryHub.Logistica.Application.DTOs;
using DeliveryHub.Logistica.Application.Queries;
using DeliveryHub.Logistica.Domain.Interfaces;
using MediatR;

namespace DeliveryHub.Logistica.Application.Handlers;

public class EntregaHandler :
    IRequestHandler<ObterEntregaPorPedidoQuery, EntregaDto?>,
    IRequestHandler<ObterEntregadoresDisponiveisQuery, IEnumerable<EntregadorDto>>
{
    private readonly IEntregaRepository _entregaRepository;
    private readonly IEntregadorRepository _entregadorRepository;

    // Injetamos os dois repositórios no construtor
    public EntregaHandler(IEntregaRepository entregaRepository, IEntregadorRepository entregadorRepository)
    {
        _entregaRepository = entregaRepository;
        _entregadorRepository = entregadorRepository;
    }

    // 1. QUERY: Obter Status da Entrega
    public async Task<EntregaDto?> Handle(ObterEntregaPorPedidoQuery request, CancellationToken cancellationToken)
    {
        var entrega = await _entregaRepository.ObterPorPedidoIdAsync(request.PedidoId);

        if (entrega is null) return null;

        return new EntregaDto(
            entrega.Id,
            entrega.PedidoId,
            entrega.Status.ToString(),
            entrega.EnderecoDestino,
            entrega.Entregador?.Nome,    // Mapeia para NomeEntregador
            entrega.Entregador?.Veiculo, // Mapeia para VeiculoEntregador
            entrega.CriadoEm,
            entrega.SaiuParaEntregaEm,
            entrega.EntregueEm
        );
    }

    // 2. QUERY: Listar Entregadores Disponíveis
    public async Task<IEnumerable<EntregadorDto>> Handle(ObterEntregadoresDisponiveisQuery request, CancellationToken cancellationToken)
    {
        // Busca a lista através do repositório especializado em entregadores
        var entregadores = await _entregadorRepository.ObterTodosDisponiveisAsync();

        return entregadores.Select(e => new EntregadorDto(
            e.Id,
            e.Nome,
            e.Veiculo,
            e.Latitude,
            e.Longitude
        ));
    }
}