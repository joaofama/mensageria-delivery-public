using DeliveryHub.Pagamentos.Application.Commands;
using DeliveryHub.Pagamentos.Application.Services.FormasPagamento;
using DeliveryHub.Pagamentos.Domain.Entities;
using DeliveryHub.Pagamentos.Domain.Enums;
using MediatR;

namespace DeliveryHub.Pagamentos.Application.Handlers;

public class ProcessarPagamentoCommandHandler : IRequestHandler<ProcessarPagamentoCommand, bool>
{
    private readonly IReadOnlyDictionary<MetodoPagamento, IFormaPagamento> _formas;

    public ProcessarPagamentoCommandHandler(IEnumerable<IFormaPagamento> formas)
    {
        _formas = formas.ToDictionary(f => f.Metodo, f => f);
    }

    public async Task<bool> Handle(ProcessarPagamentoCommand request, CancellationToken cancellationToken)
    {
        // 1. Converte o ID para o Smart Enum (Valida se o ID existe, ex: 1 -> Pix)
        var metodoEnum = MetodoPagamento.DeId(request.MetodoPagamento);

        // 2. Mapeia os itens
        var itensPagamento = request.Itens.Select(i => new PagamentoItem(
            i.Nome,
            i.Quantidade,
            i.PrecoUnitario
        )).ToList();

        // 3. CORREÇÃO: Passamos o ID (int), não o Nome (string)
        var pagamento = new Pagamento(
            request.PedidoId,
            request.ClienteNome,
            request.EnderecoEntrega,
            request.ValorTotal,
            metodoEnum.Id,        // <--- AQUI: Passamos o INT (1, 2 ou 3)
            itensPagamento);

        // 4. Busca a estratégia (Strategy Pattern)
        if (!_formas.TryGetValue(metodoEnum, out var forma))
            throw new NotSupportedException($"Forma de pagamento {request.MetodoPagamento} não configurada.");

        // 5. Executa o processamento
        await forma.ProcessarAsync(pagamento, cancellationToken);

        return true;
    }
}