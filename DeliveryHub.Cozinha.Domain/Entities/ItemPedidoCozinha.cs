namespace DeliveryHub.Cozinha.Domain.Entities;

public class ItemPedidoCozinha
{
    public Guid Id { get; private set; }
    public string Nome { get; private set; } = null!;
    public int Quantidade { get; private set; }

    private ItemPedidoCozinha() {}

    public ItemPedidoCozinha(string nome, int quantidade)
    {
        Id = Guid.NewGuid();
        Nome = nome;
        Quantidade = quantidade;
    }
}