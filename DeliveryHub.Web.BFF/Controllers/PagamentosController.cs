using DeliveryHub.Web.BFF.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace DeliveryHub.Web.BFF.Controllers
{
    [ApiController]
    [Route("api/web/pagamentos")]
    public class PagamentosController : ControllerBase
    {
        private readonly IPagamentoService _pagamentoService;
        private readonly ILogger<PagamentosController> _logger;

        public PagamentosController(IPagamentoService pagamentoService, ILogger<PagamentosController> logger)
        {
            _pagamentoService = pagamentoService;
            _logger = logger;
        }

        /// <summary>
        /// Confirma manualmente o pagamento de um pedido (Simulação de Gateway/Admin).
        /// </summary>
        [HttpPost("{id}/confirmar")]
        public async Task<IActionResult> Confirmar(Guid id)
        {
            _logger.LogInformation("BFF: Recebida solicitação de confirmação para o pagamento {PagamentoId}.", id);

            var sucesso = await _pagamentoService.ConfirmarPagamentoAsync(id);

            if (!sucesso)
            {
                _logger.LogWarning("BFF: Não foi possível processar a confirmação do pagamento {PagamentoId}.", id);
                return BadRequest("Erro ao confirmar pagamento no microsserviço de Pagamentos.");
            }

            _logger.LogInformation("BFF: Pagamento {PagamentoId} confirmado com sucesso via BFF.", id);

            return Ok(new { mensagem = "Solicitação de confirmação enviada com sucesso!" });
        }
    }
}