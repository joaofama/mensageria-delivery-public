using DeliveryHub.Logistica.Domain.Entities;
using DeliveryHub.Logistica.Domain.Enums;
using DeliveryHub.Logistica.Domain.Interfaces;
using DeliveryHub.Logistica.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace DeliveryHub.Logistica.Infrastructure.Repositories;

public class EntregadorRepository : IEntregadorRepository
{
    private readonly LogisticaDbContext _context;

    public EntregadorRepository(LogisticaDbContext context)
    {
        _context = context;
    }

    public async Task<Entregador?> ObterPorIdAsync(Guid id)
    {
        return await _context.Entregadores.FindAsync(id);
    }

    public async Task<IEnumerable<Entregador>> ObterTodosDisponiveisAsync()
    {
        return await _context.Entregadores
            .Where(e => e.Status == StatusEntregador.Disponivel && e.Ativo)
            .ToListAsync();
    }

    public async Task<Entregador?> ObterPrimeiroDisponivelAsync()
    {
        // Regra: Pega o primeiro motoboy que não está ocupado
        return await _context.Entregadores
            .FirstOrDefaultAsync(e => e.Status == StatusEntregador.Disponivel && e.Ativo);
    }

    public async Task AdicionarAsync(Entregador entregador)
    {
        await _context.Entregadores.AddAsync(entregador);
        await _context.SaveChangesAsync();
    }

    public async Task AtualizarAsync(Entregador entregador)
    {
        _context.Entregadores.Update(entregador);
        await _context.SaveChangesAsync();
    }
}