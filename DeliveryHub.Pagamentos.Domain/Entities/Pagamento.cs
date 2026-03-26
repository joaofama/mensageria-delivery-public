namespace DeliveryHub.Pagamentos.Domain.Entities;

public class Pagamento
{
    public Guid Id { get; private set; }
    public Guid PedidoId { get; private set; }
    public string NomeCliente { get; private set; }
    public string EnderecoEntrega { get; private set; }
    public decimal Valor { get; private set; }

    // MUDANÇA: Usamos StatusId (int) e Objeto de Navegação
    public int StatusId { get; private set; }
    public virtual StatusPagamento Status { get; private set; }

    public int MetodoPagamento { get; private set; } // Mantendo simples como int por enquanto

    // Datas de Auditoria
    public DateTime CriadoEm { get; private set; }
    public DateTime? AtualizadoEm { get; private set; }

    // NOVO CAMPO: Para exibir a data exata no Dashboard
    public DateTime? ProcessadoEm { get; private set; }

    private readonly List<PagamentoItem> _itens = new();
    public IReadOnlyCollection<PagamentoItem> Itens => _itens;

    // Construtor vazio para o EF Core
    private Pagamento() { }

    public Pagamento(Guid pedidoId, string nomeCliente, string enderecoEntrega, decimal valor, int metodoPagamento, List<PagamentoItem> itens)
    {
        Id = Guid.NewGuid();
        PedidoId = pedidoId;
        NomeCliente = nomeCliente;
        EnderecoEntrega = enderecoEntrega;
        Valor = valor;
        MetodoPagamento = metodoPagamento;

        StatusId = StatusPagamento.Pendente; // ID 0
        CriadoEm = DateTime.UtcNow;

        if (itens == null || !itens.Any()) throw new ArgumentException("Pagamento sem itens.");
        _itens = itens;
    }

    public void Aprovar()
    {
        if (StatusId != StatusPagamento.Pendente)
            throw new InvalidOperationException($"Status inválido para aprovação: {StatusId}");

        StatusId = StatusPagamento.Aprovado; // ID 1

        // Marca o momento exato da aprovação para o Dashboard
        ProcessadoEm = DateTime.UtcNow;

        AtualizadoEm = DateTime.UtcNow;
    }
}