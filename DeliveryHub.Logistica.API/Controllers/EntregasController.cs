using DeliveryHub.Logistica.Application.Commands;
using DeliveryHub.Logistica.Application.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace DeliveryHub.Logistica.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class EntregasController : ControllerBase
{
    private readonly IMediator _mediator;

    public EntregasController(IMediator mediator)
    {
        _mediator = mediator;
    }

    // 1. GET: Rastrear entrega pelo ID do Pedido
    [HttpGet("{pedidoId}")]
    public async Task<IActionResult> ObterPorPedido(Guid pedidoId)
    {
        var resultado = await _mediator.Send(new ObterEntregaPorPedidoQuery(pedidoId));
        if (resultado is null)
            return NotFound("Entrega não encontrada. Verifique se o pedido já saiu da cozinha.");
        return Ok(resultado);
    }

    // 2. GET: Listar entregadores livres
    [HttpGet("entregadores-disponiveis")]
    public async Task<IActionResult> ObterEntregadoresDisponiveis()
    {
        var resultado = await _mediator.Send(new ObterEntregadoresDisponiveisQuery());
        return Ok(resultado);
    }


    // --- NOVAS ROTAS PARA O CICLO DE VIDA REAL ---

    // 3. PATCH: Iniciar deslocamento (De AguardandoEntregador -> ACaminho)
    // Chamado quando o motoboy clica em "Retirar na Loja / Iniciar Entrega"
    [HttpPost("{pedidoId}/coletar")]
    public async Task<IActionResult> ColetarPedido(Guid pedidoId)
    {
        // Usamos o comando genérico de atualização que criamos anteriormente
        var sucesso = await _mediator.Send(new AtualizarStatusEntregaCommand(pedidoId, "coletar"));

        if (!sucesso)
            return BadRequest("Não foi possível coletar o pedido. Verifique o status atual.");

        return NoContent();
    }

    // 4. PATCH: Finalizar entrega (De ACaminho -> Entregue)
    // Chamado quando o motoboy clica em "Confirmar Entrega ao Cliente"
    [HttpPost("{pedidoId}/confirmar")]
    public async Task<IActionResult> ConfirmarEntrega(Guid pedidoId)
    {
        var sucesso = await _mediator.Send(new AtualizarStatusEntregaCommand(pedidoId, "entregar"));

        if (!sucesso)
            return BadRequest("Não foi possível confirmar a entrega. Verifique se o pedido já saiu para entrega.");

        return NoContent();
    }
}