using DeliveryHub.Cozinha.Domain.Enums;

namespace DeliveryHub.Cozinha.Domain.Entities;

public class PedidoCozinha
{
    public Guid Id { get; private set; }
    public Guid PedidoId { get; private set; }
    public string NomeCliente { get; private set; }     // Adicionado
    public string EnderecoEntrega { get; private set; } // Adicionado
    public StatusPreparo Status { get; private set; }
    public DateTime RecebidoEm { get; private set; }
    public DateTime? IniciadoEm { get; private set; }
    public DateTime? FinalizadoEm { get; private set; }

    private readonly List<ItemPedidoCozinha> _itens = new();
    public IReadOnlyCollection<ItemPedidoCozinha> Itens => _itens;

    private PedidoCozinha() { }

    // Construtor atualizado para receber os dados de entrega
    public PedidoCozinha(Guid pedidoId, string nomeCliente, string enderecoEntrega, List<ItemPedidoCozinha> itens)
    {
        Id = Guid.NewGuid();
        PedidoId = pedidoId;
        NomeCliente = nomeCliente;
        EnderecoEntrega = enderecoEntrega;
        Status = StatusPreparo.Recebido;
        RecebidoEm = DateTime.UtcNow;
        _itens = itens;
    }

    public void IniciarPreparo()
    {
        if (Status != StatusPreparo.Recebido) return;

        Status = StatusPreparo.EmPreparo;
        IniciadoEm = DateTime.UtcNow;
    }

    public void FinalizarPreparo()
    {
        // AJUSTE: Permite finalizar se estiver 'Recebido' (0) ou 'EmPreparo' (1)
        if (Status != StatusPreparo.Recebido && Status != StatusPreparo.EmPreparo)
            return;

        Status = StatusPreparo.Pronto;
        FinalizadoEm = DateTime.UtcNow;
    }
}