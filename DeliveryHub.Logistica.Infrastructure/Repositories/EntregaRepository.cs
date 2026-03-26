using DeliveryHub.Logistica.Domain.Entities;
using DeliveryHub.Logistica.Domain.Interfaces;
using DeliveryHub.Logistica.Infrastructure.Persistence; // Ajustado para o seu namespace
using Microsoft.EntityFrameworkCore;

namespace DeliveryHub.Logistica.Infrastructure.Repositories;

public class EntregaRepository : IEntregaRepository
{
    private readonly LogisticaDbContext _context;

    public EntregaRepository(LogisticaDbContext context)
    {
        _context = context;
    }

    public async Task<Entrega?> ObterPorIdAsync(Guid id)
    {
        // Usamos o Include para carregar os dados do Entregador junto, 
        // essencial para a sua consulta de auditoria SQL.
        return await _context.Entregas
            .Include(e => e.Entregador)
            .FirstOrDefaultAsync(e => e.Id == id);
    }

    public async Task<Entrega?> ObterPorPedidoIdAsync(Guid pedidoId)
    {
        return await _context.Entregas
            .Include(e => e.Entregador)
            .FirstOrDefaultAsync(e => e.PedidoId == pedidoId);
    }

    public async Task AdicionarAsync(Entrega entrega)
    {
        await _context.Entregas.AddAsync(entrega);
        await _context.SaveChangesAsync();
    }

    public async Task AtualizarAsync(Entrega entrega)
    {
        _context.Entregas.Update(entrega);
        await _context.SaveChangesAsync();
    }
}