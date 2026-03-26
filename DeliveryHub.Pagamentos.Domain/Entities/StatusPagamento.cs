namespace DeliveryHub.Pagamentos.Domain.Entities;

public class StatusPagamento
{
    public int Id { get; private set; }
    public string Descricao { get; private set; }

    private StatusPagamento() { }
    public StatusPagamento(int id, string descricao)
    {
        Id = id;
        Descricao = descricao;
    }

    // Constantes para evitar Magic Numbers
    public const int Pendente = 0;
    public const int Aprovado = 1;
    public const int Recusado = 2;
}