using DeliveryHub.Pagamentos.Domain.Enums;
using DeliveryHub.Pagamentos.Domain.Entities;

namespace DeliveryHub.Pagamentos.Application.Services.FormasPagamento;

public interface IFormaPagamento
{
    // O Handler vai usar esta propriedade para montar o dicionário
    MetodoPagamento Metodo { get; }
    Task ProcessarAsync(Pagamento pagamento, CancellationToken ct);
}