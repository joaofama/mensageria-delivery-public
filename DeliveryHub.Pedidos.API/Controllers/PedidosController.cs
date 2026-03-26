using DeliveryHub.Pedidos.Application.Commands;
using DeliveryHub.Pedidos.Application.Queries;
using DeliveryHub.Pedidos.Application.DTOs;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace DeliveryHub.Pedidos.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PedidosController : ControllerBase
{
    private readonly IMediator _mediator;

    public PedidosController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPost]
    [ProducesResponseType(typeof(Guid), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CriarPedido([FromBody] CriarPedidoCommand command)
    {
        var pedidoId = await _mediator.Send(command);
        return CreatedAtAction(nameof(ObterPorId), new { id = pedidoId }, pedidoId);
    }

    [HttpGet("{id}")]
    [ProducesResponseType(typeof(PedidoDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ObterPorId(Guid id)
    {
        var query = new ObterPedidoPorIdQuery(id);
        var pedido = await _mediator.Send(query);

        if (pedido is null)
            return NotFound();

        return Ok(pedido);
    }

    /// <summary>
    /// Lista pedidos com filtros opcionais.
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<PedidoDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> ObterTodos(
            [FromQuery] string? id, // <--- AGORA ACEITA TEXTO PARCIAL
            [FromQuery] string? clienteNome,
            [FromQuery] int? statusId,
            [FromQuery] DateTime? dataInicio,
            [FromQuery] DateTime? dataFim)
    {
        var query = new ListarPedidosQuery(id, clienteNome, statusId, dataInicio, dataFim);
        var pedidos = await _mediator.Send(query);

        return Ok(pedidos);
    }

    /// <summary>
    /// NOVO: Retorna a lista de status da tabela de referência (StatusPedido)
    /// </summary>
    [HttpGet("status")]
    [ProducesResponseType(typeof(IEnumerable<StatusPedidoDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> ListarStatus()
    {
        var query = new ListarStatusPedidoQuery();
        var status = await _mediator.Send(query);

        return Ok(status);
    }
}