namespace DeliveryHub.Pedidos.Domain.Aggregates.PedidoAggregate;

public class StatusPedido
{
    public int Id { get; private set; }
    public string Descricao { get; private set; }

    private StatusPedido() { }

    public StatusPedido(int id, string descricao)
    {
        Id = id;
        Descricao = descricao;
    }

    // IDs sincronizados com o banco SQL
    public const int Cancelado = 1;
    public const int AguardandoPagamento = 2;
    public const int Pago = 3;
    public const int EmPreparo = 4;
    public const int Pronto = 5;
    public const int EmTransporte = 6;
    public const int Entregue = 7;
}