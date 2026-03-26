using DeliveryHub.Pagamentos.Application.DTOs;
using MediatR;

namespace DeliveryHub.Pagamentos.Application.Queries;


// A Query que o Mediator vai disparar
public record ObterStatusPagamentoQuery(Guid PedidoId) : IRequest<PagamentoStatusDto?>;