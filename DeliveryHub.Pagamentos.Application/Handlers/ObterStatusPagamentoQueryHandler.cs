using DeliveryHub.Pagamentos.Application.DTOs;
using DeliveryHub.Pagamentos.Domain.Interfaces;
using MediatR;

namespace DeliveryHub.Pagamentos.Application.Queries;

public class ObterStatusPagamentoQueryHandler : IRequestHandler<ObterStatusPagamentoQuery, PagamentoStatusDto?>
{
    private readonly IPagamentoRepository _repository;

    public ObterStatusPagamentoQueryHandler(IPagamentoRepository repository)
    {
        _repository = repository;
    }

    public async Task<PagamentoStatusDto?> Handle(ObterStatusPagamentoQuery request, CancellationToken cancellationToken)
    {
        // Busca o pagamento no repositório
        // IMPORTANTE: O repositório idealmente deve fazer .Include(x => x.Status)
        var pagamento = await _repository.ObterPorPedidoIdAsync(request.PedidoId);

        if (pagamento == null) return null;

        return new PagamentoStatusDto(
            pagamento.PedidoId,
            ObterDescricaoStatus(pagamento), // Método seguro para pegar o texto do status
            pagamento.ProcessadoEm // <--- RETORNA A DATA EXATA DO BANCO (Nova propriedade)
        );
    }

    // Helper para garantir que retornamos uma string válida mesmo se o EF Core não carregar o objeto Status
    private static string ObterDescricaoStatus(DeliveryHub.Pagamentos.Domain.Entities.Pagamento p)
    {
        // 1. Tenta pegar do objeto de navegação (Se veio do Include)
        if (p.Status != null) return p.Status.Descricao;

        // 2. Fallback: Converte o ID manualmente se o objeto estiver nulo
        return p.StatusId switch
        {
            0 => "Pendente",
            1 => "Aprovado",
            2 => "Recusado",
            3 => "Estornado",
            _ => "Desconhecido"
        };
    }
}