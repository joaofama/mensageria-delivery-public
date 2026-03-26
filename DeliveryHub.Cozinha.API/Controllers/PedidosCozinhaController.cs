using DeliveryHub.Cozinha.Application.Commands;
using DeliveryHub.Cozinha.Application.Handlers;
using DeliveryHub.Cozinha.Application.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace DeliveryHub.Cozinha.API.Controllers;

[ApiController]
[Route("api/cozinha/pedidos")] // Rota base correta
public class PedidosCozinhaController : ControllerBase
{
    private readonly IMediator _mediator;

    public PedidosCozinhaController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet("fila")]
    public async Task<IActionResult> ObterFila()
    {
        var resultado = await _mediator.Send(new ObterFilaCozinhaQuery());
        return Ok(resultado);
    }

    /// <summary>
    /// Altera o status para 'Em Preparo'.
    /// </summary>
    [HttpPost("{id}/iniciar")] // <--- ALTERADO PARA POST
    public async Task<IActionResult> IniciarPreparo(Guid id)
    {
        var sucesso = await _mediator.Send(new IniciarPreparoCommand(id));

        if (!sucesso)
            return NotFound(new { mensagem = "Pedido não encontrado na base da cozinha." });

        return NoContent();
    }

    /// <summary>
    /// Altera o status para 'Pronto' e dispara evento para Logística.
    /// </summary>
    [HttpPost("{id}/finalizar")] // <--- ALTERADO PARA POST
    public async Task<IActionResult> FinalizarPreparo(Guid id)
    {
        var sucesso = await _mediator.Send(new FinalizarPreparoCommand(id));

        return sucesso ? NoContent() : NotFound(new { mensagem = "Não foi possível finalizar o pedido." });
    }


    [HttpGet("{id}")] // Rota: api/cozinha/pedidos/{id}
    public async Task<IActionResult> ObterStatus(Guid id)
    {
        var resultado = await _mediator.Send(new ObterStatusPreparoQuery(id));

        if (resultado == null)
            return NotFound(new { mensagem = "Pedido não encontrado na cozinha." });

        return Ok(resultado);
    }
}