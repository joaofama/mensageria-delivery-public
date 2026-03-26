using System.ComponentModel.DataAnnotations;

namespace DeliveryHub.Web.BFF.DTOs
{
    public class CriarPedidoDTO
    {
        [Required(ErrorMessage = "O nome do cliente é obrigatório.")]
        [StringLength(100, MinimumLength = 3, ErrorMessage = "O nome deve ter entre 3 e 100 caracteres.")]
        public string ClienteNome { get; set; }

        [Required(ErrorMessage = "O endereço de entrega é obrigatório.")]
        public string EnderecoEntrega { get; set; }

        [Required(ErrorMessage = "O método de pagamento deve ser informado.")]
        [Range(1, 10, ErrorMessage = "Método de pagamento inválido.")]
        public int MetodoPagamento { get; set; }

        [Required]
        [MinLength(1, ErrorMessage = "O pedido deve conter pelo menos um item.")]
        public List<ItemPedidoDTO> Itens { get; set; }
    }

    public class ItemPedidoDTO
    {
        [Required(ErrorMessage = "O ID do produto é obrigatório.")]
        public Guid ProdutoId { get; set; }

        [Required(ErrorMessage = "O nome do produto é obrigatório.")]
        public string NomeProduto { get; set; }

        [Required]
        [Range(0.01, 10000, ErrorMessage = "O preço unitário deve ser maior que zero.")]
        public decimal PrecoUnitario { get; set; }

        [Required]
        [Range(1, 100, ErrorMessage = "A quantidade deve ser entre 1 e 100.")]
        public int Quantidade { get; set; }
    }
}