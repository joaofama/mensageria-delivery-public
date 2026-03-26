using MediatR;

namespace DeliveryHub.Logistica.Application.Commands;

// Definimos uma string ou um pequeno Enum para representar a ação desejada
public record AtualizarStatusEntregaCommand(Guid PedidoId, string Acao) : IRequest<bool>;