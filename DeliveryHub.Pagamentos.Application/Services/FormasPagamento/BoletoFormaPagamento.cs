using DeliveryHub.Pagamentos.Domain.Entities;
using DeliveryHub.Pagamentos.Domain.Interfaces;
using DeliveryHub.Pagamentos.Domain.Enums; // Adicionado para o Smart Enum
using Microsoft.Extensions.Logging;

namespace DeliveryHub.Pagamentos.Application.Services.FormasPagamento;

public class BoletoFormaPagamento : IFormaPagamento
{
    private readonly IPagamentoRepository _repositorio;
    private readonly ILogger<BoletoFormaPagamento> _logger;

    public BoletoFormaPagamento(IPagamentoRepository repositorio, ILogger<BoletoFormaPagamento> logger)
    {
        _repositorio = repositorio;
        _logger = logger;
    }

    // Agora utiliza o MetodoPagamento tipado em vez de string
    public MetodoPagamento Metodo => MetodoPagamento.Boleto;

    public async Task ProcessarAsync(Pagamento pagamento, CancellationToken ct)
    {
        // O boleto não é aprovado imediatamente (nasce pendente)
        await _repositorio.AdicionarAsync(pagamento);

        _logger.LogInformation("Boleto gerado para o Pedido {PedidoId}. Aguardando compensação bancária.", pagamento.PedidoId);
    }
}