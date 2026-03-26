using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DeliveryHub.Cozinha.Application.Commands
{
    public record IniciarPreparoCommand(Guid PedidoInternoId) : IRequest<bool>;
}
