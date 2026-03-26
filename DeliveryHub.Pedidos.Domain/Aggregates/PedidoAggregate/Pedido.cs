namespace DeliveryHub.Pedidos.Domain.Aggregates.PedidoAggregate;

public class Pedido
{
    public Guid Id { get; private set; }
    public string ClienteNome { get; private set; }
    public decimal ValorTotal { get; private set; }

    // --- MUDANÇA AQUI: Usamos INT direto ---
    public int StatusId { get; private set; }

    // Navegação para o EF trazer a descrição (ex: "Pago")
    public virtual StatusPedido Status { get; private set; }
    // ----------------------------------------

    public string EnderecoEntrega { get; private set; }
    public int MetodoPagamento { get; private set; }
    public DateTime CriadoEm { get; private set; }

    private readonly List<PedidoItem> _itens = new();
    public IReadOnlyCollection<PedidoItem> Itens => _itens;

    private Pedido() { }

    public Pedido(string clienteNome, string enderecoEntrega, int metodoPagamento)
    {
        if (string.IsNullOrEmpty(enderecoEntrega))
            throw new ArgumentNullException(nameof(enderecoEntrega));

        Id = Guid.NewGuid();
        ClienteNome = clienteNome;
        EnderecoEntrega = enderecoEntrega;
        MetodoPagamento = metodoPagamento;
        CriadoEm = DateTime.UtcNow;

        // Definimos o ID inicial fixo (baseado no script SQL)
        StatusId = StatusPedido.AguardandoPagamento; // ou coloque 1 direto se preferir
    }

    public void AdicionarItem(Guid produtoId, string nome, decimal preco, int qtd)
    {
        var item = new PedidoItem(produtoId, nome, preco, qtd);
        _itens.Add(item);
        ValorTotal = _itens.Sum(x => x.CalcularSubtotal());
    }

    public void MarcarComoPago()
    {
        // Validação usando o ID (INT)
        if (StatusId != StatusPedido.AguardandoPagamento)
        {
            throw new InvalidOperationException($"Não é possível confirmar pagamento. Status atual ID: {StatusId}");
        }

        StatusId = StatusPedido.Pago;
    }

    public void AtualizarStatusSistema(int novoStatusId)
    {
        StatusId = novoStatusId;
    }
}