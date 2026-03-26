using DeliveryHub.Web.BFF.Integrations.Interfaces;
using DeliveryHub.Web.BFF.Integrations.Responses;
using DeliveryHub.Web.BFF.Services.Interfaces;

namespace DeliveryHub.Web.BFF.Services;

public class CozinhaService : ICozinhaService
{
    private readonly ICozinhaClient _cozinhaClient;
    private readonly ILogger<CozinhaService> _logger;

    public CozinhaService(ICozinhaClient cozinhaClient, ILogger<CozinhaService> logger)
    {
        _cozinhaClient = cozinhaClient;
        _logger = logger;
    }

    public async Task<IEnumerable<CozinhaFilaResponse>> ObterFilaTrabalhoAsync()
    {
        _logger.LogInformation("BFF: Solicitando atualização da fila de trabalho da cozinha.");
        return await _cozinhaClient.ObterFilaTrabalho();
    }

    public async Task<bool> IniciarPreparoAsync(Guid pedidoId)
    {
        _logger.LogInformation("BFF: Processando comando para INICIAR preparo do pedido {PedidoId}.", pedidoId);
        return await _cozinhaClient.IniciarPreparo(pedidoId);
    }

    public async Task<bool> FinalizarPreparoAsync(Guid pedidoId)
    {
        _logger.LogInformation("BFF: Processando comando para FINALIZAR preparo do pedido {PedidoId}.", pedidoId);
        return await _cozinhaClient.FinalizarPreparo(pedidoId);
    }
}