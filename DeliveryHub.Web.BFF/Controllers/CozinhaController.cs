using DeliveryHub.Web.BFF.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace DeliveryHub.Web.BFF.Controllers
{
    [ApiController]
    [Route("api/web/cozinha")]
    public class CozinhaController : ControllerBase
    {
        private readonly ICozinhaService _cozinhaService;
        private readonly ILogger<CozinhaController> _logger;

        public CozinhaController(ICozinhaService cozinhaService, ILogger<CozinhaController> logger)
        {
            _cozinhaService = cozinhaService;
            _logger = logger;
        }

        [HttpGet("fila")]
        public async Task<IActionResult> GetFila()
        {
            _logger.LogInformation("BFF: Requisição recebida para listar a fila da cozinha.");

            var fila = await _cozinhaService.ObterFilaTrabalhoAsync();
            return Ok(fila);
        }

        [HttpPost("iniciar/{pedidoId}")]
        public async Task<IActionResult> Iniciar(Guid pedidoId)
        {
            _logger.LogInformation("BFF: Requisição recebida para INICIAR preparo do pedido {PedidoId}.", pedidoId);

            var sucesso = await _cozinhaService.IniciarPreparoAsync(pedidoId);

            if (!sucesso)
            {
                _logger.LogWarning("BFF: Não foi possível processar o início de preparo do pedido {PedidoId}.", pedidoId);
                return BadRequest("Erro ao iniciar preparo no microsserviço de Cozinha.");
            }

            return Ok(new { mensagem = "Preparo iniciado com sucesso." });
        }

        [HttpPost("finalizar/{pedidoId}")]
        public async Task<IActionResult> Finalizar(Guid pedidoId)
        {
            _logger.LogInformation("BFF: Requisição recebida para FINALIZAR preparo do pedido {PedidoId}.", pedidoId);

            var sucesso = await _cozinhaService.FinalizarPreparoAsync(pedidoId);

            if (!sucesso)
            {
                _logger.LogWarning("BFF: Não foi possível processar a finalização do preparo do pedido {PedidoId}.", pedidoId);
                return BadRequest("Erro ao finalizar preparo no microsserviço de Cozinha.");
            }

            return Ok(new { mensagem = "Preparo finalizado com sucesso." });
        }
    }
}