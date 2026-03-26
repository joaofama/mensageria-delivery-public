using DeliveryHub.Logistica.Domain.Enums;

namespace DeliveryHub.Logistica.Domain.Entities;

public class Entregador
{
    public Guid Id { get; private set; }
    public string Nome { get; private set; }
    public string Cpf { get; private set; }
    public string Veiculo { get; private set; }
    public StatusEntregador Status { get; private set; }

    // Coordenadas para geolocalização
    public decimal? Latitude { get; private set; }
    public decimal? Longitude { get; private set; }
    public bool Ativo { get; private set; }

    // Construtor privado exigido pelo EF Core
    private Entregador()
    {
        Nome = null!;
        Cpf = null!;
        Veiculo = null!;
    }

    // Construtor principal para criação de novos entregadores
    public Entregador(string nome, string cpf, string veiculo)
    {
        Id = Guid.NewGuid();
        Nome = nome;
        Cpf = cpf;
        Veiculo = veiculo;
        Status = StatusEntregador.Offline; // Inicia offline por padrão
        Ativo = true;
    }

    /// <summary>
    /// Coloca o entregador na fila de prontidão para aceitar entregas.
    /// </summary>
    public void FicarDisponivel()
    {
        if (!Ativo)
            throw new InvalidOperationException("Não é possível alterar o status de um entregador inativo.");

        Status = StatusEntregador.Disponivel;
    }

    /// <summary>
    /// Remove o entregador da fila de prontidão.
    /// </summary>
    public void FicarOffline()
    {
        if (Status == StatusEntregador.Ocupado)
            throw new InvalidOperationException("O entregador não pode ficar offline enquanto possui uma entrega em curso.");

        Status = StatusEntregador.Offline;
    }

    /// <summary>
    /// Atualiza as coordenadas geográficas do entregador.
    /// </summary>
    public void AtualizarLocalizacao(decimal lat, decimal lon)
    {
        Latitude = lat;
        Longitude = lon;
    }

    /// <summary>
    /// Altera o status para ocupado no momento da alocação de uma entrega.
    /// </summary>
    public void PegarEntrega()
    {
        if (Status != StatusEntregador.Disponivel)
            throw new InvalidOperationException("O entregador deve estar disponível para aceitar uma nova entrega.");

        Status = StatusEntregador.Ocupado;
    }

    /// <summary>
    /// Libera o entregador após a conclusão bem-sucedida de uma entrega.
    /// </summary>
    public void FinalizarTrabalhoAtual()
    {
        Status = StatusEntregador.Disponivel;
    }

    /// <summary>
    /// Desativa o cadastro do entregador no sistema (Ex: banimento ou descadastramento).
    /// </summary>
    public void Desativar()
    {
        Ativo = false;
        Status = StatusEntregador.Offline;
    }
}