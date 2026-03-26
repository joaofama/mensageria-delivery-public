using DeliveryHub.Cozinha.Domain.Entities;
using DeliveryHub.Cozinha.Domain.Enums;
using DeliveryHub.Cozinha.Domain.Interfaces;
using DeliveryHub.Cozinha.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace DeliveryHub.Cozinha.Infrastructure.Repositories;

public class CozinhaRepository : ICozinhaRepository
{
    private readonly CozinhaDbContext _context;

    public CozinhaRepository(CozinhaDbContext context)
    {
        _context = context;
    }

    public async Task AdicionarAsync(PedidoCozinha pedido)
    {
        await _context.PedidosCozinha.AddAsync(pedido);
        await _context.SaveChangesAsync();
    }

    public async Task AtualizarAsync(PedidoCozinha pedido)
    {
        _context.PedidosCozinha.Update(pedido);
        await _context.SaveChangesAsync();
    }

    public async Task<PedidoCozinha?> ObterPorIdAsync(Guid id)
    {
        return await _context.PedidosCozinha
            .Include(p => p.Itens)
            .FirstOrDefaultAsync(p => p.Id == id);
    }

    public async Task<PedidoCozinha?> ObterPorPedidoIdAsync(Guid pedidoId)
    {
        return await _context.PedidosCozinha
            .Include(p => p.Itens)
            .FirstOrDefaultAsync(p => p.PedidoId == pedidoId);
    }

    public async Task<IEnumerable<PedidoCozinha>> ObterFilaAtivaAsync()
    {
        return await _context.PedidosCozinha
            .Include(p => p.Itens)
            .Where(p => p.Status != StatusPreparo.Pronto)
            .OrderBy(p => p.RecebidoEm)
            .ToListAsync();
    }
}