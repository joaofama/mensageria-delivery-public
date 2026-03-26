using DeliveryHub.Logistica.Domain.Enums;

namespace DeliveryHub.Logistica.Domain.Entities;

public class Entrega
{
    // Propriedades com private set para garantir a integridade do domínio (DDD)
    public Guid Id { get; private set; }
    public Guid PedidoId { get; private set; }
    public Guid? EntregadorId { get; private set; }

    public StatusEntrega Status { get; private set; }
    public string EnderecoDestino { get; private set; }
    public decimal ValorFrete { get; private set; }

    public DateTime CriadoEm { get; private set; }
    public DateTime? SaiuParaEntregaEm { get; private set; }
    public DateTime? EntregueEm { get; private set; }

    // Propriedade de Navegação para o Entity Framework
    public virtual Entregador? Entregador { get; private set; }

    // Construtor privado exigido pelo EF Core para materialização
    private Entrega()
    {
        EnderecoDestino = null!;
    }

    // Construtor principal: A entrega nasce sempre como 'Criada' (0)
    public Entrega(Guid pedidoId, string enderecoDestino, decimal valorFrete)
    {
        Id = Guid.NewGuid();
        PedidoId = pedidoId;
        EnderecoDestino = enderecoDestino;
        ValorFrete = valorFrete;
        Status = StatusEntrega.Criada;
        CriadoEm = DateTime.UtcNow;
    }

    /// <summary>
    /// ETAPA 1: Vincula um motoboy à entrega (Sistema -> Entregador).
    /// </summary>
    public void AlocarEntregador(Entregador entregador)
    {
        if (Status != StatusEntrega.Criada)
            throw new InvalidOperationException($"Não é possível alocar entregador para uma entrega no status {Status}.");

        if (entregador == null)
            throw new ArgumentNullException(nameof(entregador));

        // Aciona a lógica no entregador para ficar 'Ocupado'
        entregador.PegarEntrega();

        EntregadorId = entregador.Id;
        Entregador = entregador;

        // Transição: Criada (0) -> AguardandoEntregador (1)
        Status = StatusEntrega.AguardandoEntregador;
    }

    /// <summary>
    /// ETAPA 2: O motoboy retira o pedido na cozinha e inicia o trajeto (Saiu para entrega).
    /// </summary>
    public void IniciarDeslocamento()
    {
        if (Status != StatusEntrega.AguardandoEntregador)
            throw new InvalidOperationException("A entrega precisa ter um entregador alocado e estar aguardando coleta.");

        // Transição: AguardandoEntregador (1) -> ACaminho (2)
        Status = StatusEntrega.ACaminho;
        SaiuParaEntregaEm = DateTime.UtcNow;
    }

    /// <summary>
    /// ETAPA 3: O motoboy confirma que o cliente recebeu o pedido (Finalizado).
    /// </summary>
    public void ConfirmarEntrega()
    {
        if (Status != StatusEntrega.ACaminho)
            throw new InvalidOperationException("A entrega só pode ser finalizada se estiver em trânsito (A Caminho).");

        // Transição: ACaminho (2) -> Entregue (3)
        Status = StatusEntrega.Entregue;
        EntregueEm = DateTime.UtcNow;

        // Libera o entregador para novos trabalhos (Ficar Disponível)
        Entregador?.FinalizarTrabalhoAtual();
    }
}