using DeliveryHub.Logistica.Application.DTOs;
using MediatR;

namespace DeliveryHub.Logistica.Application.Queries;

public record ObterEntregadoresDisponiveisQuery : IRequest<IEnumerable<EntregadorDto>>;