namespace DeliveryHub.Pagamentos.Domain.Entities;

public class PagamentoItem
{
    public Guid Id { get; private set; }
    public string Nome { get; private set; }
    public int Quantidade { get; private set; }
    public decimal PrecoUnitario { get; private set; }

    private PagamentoItem() { } // Para o EF Core

    public PagamentoItem(string nome, int quantidade, decimal precoUnitario)
    {
        Id = Guid.NewGuid();
        Nome = nome;
        Quantidade = quantidade;
        PrecoUnitario = precoUnitario;
    }
}