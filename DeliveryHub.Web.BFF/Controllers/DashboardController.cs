using DeliveryHub.Web.BFF.DTOs;
using DeliveryHub.Web.BFF.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace DeliveryHub.Web.BFF.Controllers;

[ApiController]
[Route("api/web/dashboard")]
public class DashboardController : ControllerBase
{
    private readonly IDashboardService _dashboardService;
    private readonly ILogger<DashboardController> _logger;

    public DashboardController(IDashboardService dashboardService, ILogger<DashboardController> logger)
    {
        _dashboardService = dashboardService;
        _logger = logger;
    }

    /// <summary>
    /// Obtém a visão consolidada de um pedido (Dados do Pedido + Dados de Logística)
    /// </summary>
    [HttpGet("{pedidoId}")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(EntregaDetalhadaDTO))]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetStatusDetalhado(Guid pedidoId)
    {
        _logger.LogInformation("BFF: Requisição recebida no Dashboard para o pedido {PedidoId}.", pedidoId);

        var resultado = await _dashboardService.ObterDadosConsolidadosAsync(pedidoId);

        if (resultado == null)
        {
            _logger.LogWarning("BFF: Dashboard não conseguiu consolidar dados para o pedido {PedidoId}. Pedido inexistente ou falha na agregação.", pedidoId);
            return NotFound(new { message = "Dados do pedido não localizados ou indisponíveis no momento." });
        }

        _logger.LogInformation("BFF: Dados do Dashboard para o pedido {PedidoId} retornados com sucesso.", pedidoId);

        return Ok(resultado);
    }
}