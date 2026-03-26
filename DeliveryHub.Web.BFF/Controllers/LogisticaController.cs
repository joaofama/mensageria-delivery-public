using DeliveryHub.Web.BFF.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace DeliveryHub.Web.BFF.Controllers;

[ApiController]
[Route("api/web/logistica")]
public class LogisticaController : ControllerBase
{
    private readonly ILogisticaService _logisticaService;
    private readonly ILogger<LogisticaController> _logger;

    public LogisticaController(ILogisticaService logisticaService, ILogger<LogisticaController> logger)
    {
        _logisticaService = logisticaService;
        _logger = logger;
    }

    /// <summary>
    /// Consulta o status detalhado da entrega de um pedido.
    /// </summary>
    [HttpGet("pedido/{pedidoId}/status")]
    public async Task<IActionResult> GetStatusEntrega(Guid pedidoId)
    {
        _logger.LogInformation("BFF: Consultando status logístico do pedido {PedidoId}.", pedidoId);

        var response = await _logisticaService.ObterStatusEntregaAsync(pedidoId);

        if (response == null)
        {
            _logger.LogWarning("BFF: Entrega não encontrada para o pedido {PedidoId}.", pedidoId);
            return NotFound(new
            {
                mensagem = "A entrega para este pedido ainda não foi gerada ou não existe.",
                status = "Aguardando"
            });
        }

        return Ok(response);
    }

    /// <summary>
    /// Registra que o entregador coletou o pedido (Inicia deslocamento).
    /// </summary>
    [HttpPost("pedido/{pedidoId}/coletar")]
    public async Task<IActionResult> Coletar(Guid pedidoId)
    {
        _logger.LogInformation("BFF: Solicitando registro de coleta para o pedido {PedidoId}.", pedidoId);

        var sucesso = await _logisticaService.ColetarPedidoAsync(pedidoId);

        if (!sucesso)
            return BadRequest(new { mensagem = "Não foi possível registrar a coleta. Verifique se o pedido está pronto." });

        return Ok(new { mensagem = "Coleta realizada com sucesso. O pedido agora está a caminho!" });
    }

    /// <summary>
    /// Finaliza a entrega confirmando o recebimento pelo cliente.
    /// </summary>
    [HttpPost("pedido/{pedidoId}/confirmar")]
    public async Task<IActionResult> Confirmar(Guid pedidoId)
    {
        _logger.LogInformation("BFF: Solicitando confirmação de entrega para o pedido {PedidoId}.", pedidoId);

        var sucesso = await _logisticaService.ConfirmarEntregaAsync(pedidoId);

        if (!sucesso)
            return BadRequest(new { mensagem = "Não foi possível confirmar a entrega. Verifique se o pedido já foi coletado." });

        return Ok(new { mensagem = "Entrega confirmada com sucesso!" });
    }
}