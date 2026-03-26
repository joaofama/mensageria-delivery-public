using DeliveryHub.Web.BFF.DTOs;
using DeliveryHub.Web.BFF.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace DeliveryHub.Web.BFF.Controllers;

[ApiController]
[Route("api/web/pedidos")]
public class PedidosController : ControllerBase
{
    private readonly IPedidoService _pedidoService;
    private readonly ILogger<PedidosController> _logger;

    public PedidosController(IPedidoService pedidoService, ILogger<PedidosController> logger)
    {
        _pedidoService = pedidoService;
        _logger = logger;
    }

    /// <summary>
    /// Inicia a criação de um novo pedido no ecossistema DeliveryHub.
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> CriarPedido([FromBody] CriarPedidoDTO command)
    {
        var pedidoId = await _pedidoService.CriarPedidoAsync(command);

        if (pedidoId == null)
        {
            return BadRequest("Não foi possível processar o pedido na API de origem.");
        }

        return CreatedAtAction("GetStatusDetalhado", "Dashboard", new { pedidoId = pedidoId }, new { id = pedidoId, mensagem = "Pedido criado com sucesso!" }
        );
    }

    /// <summary>
    /// Lista pedidos com filtros de ID, Status e Intervalo de Datas.
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> ListarPedidos([FromQuery] string? id, [FromQuery] string? clienteNome, [FromQuery] int? statusId, [FromQuery] DateTime? dataInicio, [FromQuery] DateTime? dataFim)
    {
        var pedidos = await _pedidoService.ListarPedidosAsync(id, clienteNome, statusId, dataInicio, dataFim);
        return Ok(pedidos);
    }

    /// <summary>
    /// Retorna todos os status possíveis (ID e Descrição) para popular filtros no Front-end.
    /// </summary>
    [HttpGet("status-disponiveis")]
    public async Task<IActionResult> ListarStatus()
    {       
        var status = await _pedidoService.ListarStatusDisponiveisAsync();
        if (status == null || !status.Any())
        {
            return NotFound("Não foi possível recuperar a lista de status.");
        }

        return Ok(status);
    }
}