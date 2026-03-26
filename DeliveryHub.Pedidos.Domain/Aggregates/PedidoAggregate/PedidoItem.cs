
namespace DeliveryHub.Pedidos.Domain.Aggregates.PedidoAggregate
{
    public class PedidoItem
    {
        public Guid Id { get; private set; }
        public Guid ProdutoId { get; private set; }
        public string NomeProduto { get; private set; }
        public decimal PrecoUnitario { get; private set; }
        public int Quantidade { get; private set; }

        public PedidoItem(Guid produtoId, string nomeProduto, decimal precoUnitario, int quantidade)
        {
            Id = Guid.NewGuid();
            ProdutoId = produtoId;
            NomeProduto = nomeProduto;
            PrecoUnitario = precoUnitario;
            Quantidade = quantidade;
        }

        public decimal CalcularSubtotal() => PrecoUnitario * Quantidade;
    }
}
