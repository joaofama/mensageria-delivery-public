using DeliveryHub.Pagamentos.Domain.Entities;
using DeliveryHub.Pagamentos.Domain.Interfaces;
using DeliveryHub.Pagamentos.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace DeliveryHub.Pagamentos.Infrastructure.Repositories;

public class PagamentoRepository : IPagamentoRepository
{
    private readonly PagamentosDbContext _context;

    public PagamentoRepository(PagamentosDbContext context)
    {
        _context = context;
    }

    public async Task AdicionarAsync(Pagamento pagamento)
    {
        await _context.Pagamentos.AddAsync(pagamento);
        await _context.SaveChangesAsync();
    }

    public async Task<Pagamento?> ObterPorPedidoIdAsync(Guid pedidoId)
    {
        return await _context.Pagamentos
            .FirstOrDefaultAsync(p => p.PedidoId == pedidoId);
    }

    public async Task AtualizarAsync(Pagamento pagamento)
    {
        _context.Pagamentos.Update(pagamento);
        await _context.SaveChangesAsync();
    }
}