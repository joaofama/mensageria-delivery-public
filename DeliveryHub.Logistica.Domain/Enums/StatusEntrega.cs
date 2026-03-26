namespace DeliveryHub.Logistica.Domain.Enums;

public enum StatusEntrega
{
    Criada = 0,              // Pedido pronto na cozinha, aguardando alocação
    AguardandoEntregador = 1, // Sistema procurando alguém
    ACaminho = 2,            // Entregador pegou e está indo
    Entregue = 3             // Finalizado
}