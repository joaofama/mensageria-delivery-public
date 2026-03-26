using DeliveryHub.Pagamentos.Application.Queries;
using DeliveryHub.Pagamentos.Application.Commands;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace DeliveryHub.Pagamentos.API.Controllers;

[ApiController]
[Route("api/pagamentos")]
public class PagamentosController : ControllerBase
{
    private readonly IMediator _mediator;

    public PagamentosController(IMediator mediator) 
    {
        _mediator = mediator;
    }

    /// <summary>
    /// Consulta o status atual de um pagamento.
    /// </summary>
    [HttpGet("{pedidoId}/status")]
    public async Task<IActionResult> ObterStatus(Guid pedidoId)
    {
        var resultado = await _mediator.Send(new ObterStatusPagamentoQuery(pedidoId));
        return resultado != null ? Ok(resultado) : NotFound();
    }

    /// <summary>
    /// Simula o recebimento de uma confirmação de pagamento (Webhook).
    /// </summary>
    [HttpPost("confirmar")]
    public async Task<IActionResult> ConfirmarPagamento([FromBody] ConfirmarPagamentoCommand command)
    {
        var sucesso = await _mediator.Send(command);
        return sucesso ? Ok() : BadRequest(new { mensagem = "Não foi possível processar a confirmação." });
    }
}