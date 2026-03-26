using DeliveryHub.Pedidos.Domain.Aggregates.PedidoAggregate;
using DeliveryHub.Pedidos.Domain.Interfaces;
using DeliveryHub.Pedidos.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace DeliveryHub.Pedidos.Infrastructure.Repositories;

public class PedidoRepository : IPedidoRepository
{
    private readonly PedidosDbContext _context;

    public PedidoRepository(PedidosDbContext context) => _context = context;

    public async Task AdicionarAsync(Pedido pedido)
    {
        await _context.Pedidos.AddAsync(pedido);
        await _context.SaveChangesAsync();
    }

    public async Task<Pedido?> ObterPorIdAsync(Guid id)
    {
        return await _context.Pedidos
            .Include(p => p.Itens)
            .Include(p => p.Status) // Inclui o objeto Status para ter acesso à Descrição
            .FirstOrDefaultAsync(p => p.Id == id);
    }

    public async Task AtualizarAsync(Pedido pedido)
    {
        _context.Pedidos.Update(pedido);
        await _context.SaveChangesAsync();
    }

    public async Task<IEnumerable<Pedido>> ObterTodosAsync()
    {
        return await _context.Pedidos
            .Include(p => p.Status) // Inclui o objeto Status
            .AsNoTracking()
            .ToListAsync();
    }

    /// <summary>
    /// Realiza a busca filtrada diretamente no SQL Server.
    /// </summary>
    public async Task<IEnumerable<Pedido>> ObterPedidosFiltradosAsync(string? id, string? clienteNome, int? statusId,  DateTime? dataInicio, DateTime? dataFim)
    {
        var query = _context.Pedidos
            .Include(p => p.Status)
            .AsNoTracking()
            .AsQueryable();

        // 1. FILTRO DE ID HÍBRIDO
        if (!string.IsNullOrWhiteSpace(id))
        {
            // Se for um GUID válido e completo (36 chars), usa o índice (Rápido)
            if (Guid.TryParse(id, out var guidExato))
            {
                query = query.Where(p => p.Id == guidExato);
            }
            // Se for parcial (ex: "e453"), converte para texto e busca (Like)
            else
            {
                query = query.Where(p => p.Id.ToString().Contains(id));
            }
        }

        // 2. Filtro por Nome (Like)
        if (!string.IsNullOrWhiteSpace(clienteNome) && clienteNome.Length >= 3)
        {
            // EF.Functions.Like é mais seguro para SQL
            query = query.Where(p => EF.Functions.Like(p.ClienteNome, $"%{clienteNome}%"));
        }

        // 3. Status
        if (statusId.HasValue)
        {
            query = query.Where(p => p.StatusId == statusId.Value);
        }

        // 4. Datas
        if (dataInicio.HasValue)
            query = query.Where(p => p.CriadoEm >= dataInicio.Value.Date);

        if (dataFim.HasValue)
        {
            var fimDoDia = dataFim.Value.Date.AddDays(1).AddTicks(-1);
            query = query.Where(p => p.CriadoEm <= fimDoDia);
        }

        return await query.OrderByDescending(p => p.CriadoEm).ToListAsync();
    }

    /// <summary>
    /// Implementação da listagem genérica de status (Lendo da tabela StatusPedido)
    /// </summary>
    public async Task<IEnumerable<StatusPedido>> ListarStatusDisponiveisAsync()
    {
        // Acessamos o DbSet<StatusPedido> que adicionamos no Contexto
        return await _context.StatusPedido
            .AsNoTracking()
            .OrderBy(s => s.Id)
            .ToListAsync();
    }
}