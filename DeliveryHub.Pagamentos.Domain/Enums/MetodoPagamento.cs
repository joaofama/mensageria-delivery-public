namespace DeliveryHub.Pagamentos.Domain.Enums;

public class MetodoPagamento
{
    public static readonly MetodoPagamento Pix = new(1, "Pix");
    public static readonly MetodoPagamento Boleto = new(2, "Boleto");
    public static readonly MetodoPagamento CartaoCredito = new(3, "CartaoCredito");

    public int Id { get; }
    public string Nome { get; }

    private MetodoPagamento(int id, string nome)
    {
        Id = id;
        Nome = nome;
    }

    // Método auxiliar para converter string em Enum com segurança
    public static MetodoPagamento DaString(string nome)
    {
        return nome.ToLower() switch
        {
            "pix" => Pix,
            "boleto" => Boleto,
            "cartaocredito" => CartaoCredito,
            _ => throw new ArgumentException($"Método {nome} inválido")
        };
    }

    public static MetodoPagamento DeId(int id)
    {
        return id switch
        {
            1 => Pix,
            2 => Boleto,
            3 => CartaoCredito,
            // Opcional: Se vier 0 ou inválido, podemos assumir um padrão ou tratar sem dar crash
            _ => Pix
        };
    }
}