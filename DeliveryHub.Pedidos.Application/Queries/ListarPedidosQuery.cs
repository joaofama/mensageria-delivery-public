using MediatR;
using DeliveryHub.Pedidos.Application.DTOs;

namespace DeliveryHub.Pedidos.Application.Queries;

// MUDANÇA: Adicionado Id (string) e ClienteNome na ordem correta
public record ListarPedidosQuery(
    string? Id = null,         // 1. Alterado de Guid? para string? (para busca parcial)
    string? ClienteNome = null,// 2. Novo campo
    int? StatusId = null,      // 3. Existente
    DateTime? DataInicio = null, // 4. Existente
    DateTime? DataFim = null     // 5. Existente
) : IRequest<IEnumerable<PedidoDto>>;