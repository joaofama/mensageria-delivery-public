using DeliveryHub.Contracts.Events;
using DeliveryHub.Logistica.Domain.Entities;
using DeliveryHub.Logistica.Domain.Interfaces;
using MassTransit;

namespace DeliveryHub.Logistica.Worker.Consumers;

public class PedidoProntoConsumer : IConsumer<PedidoProntoEvent>
{
    private readonly ILogger<PedidoProntoConsumer> _logger;
    private readonly IEntregaRepository _entregaRepository;
    private readonly IEntregadorRepository _entregadorRepository; // Adicionado para o Match

    public PedidoProntoConsumer(
        ILogger<PedidoProntoConsumer> logger,
        IEntregaRepository entregaRepository,
        IEntregadorRepository entregadorRepository) // Injeção de ambos os repositórios
    {
        _logger = logger;
        _entregaRepository = entregaRepository;
        _entregadorRepository = entregadorRepository;
    }

    public async Task Consume(ConsumeContext<PedidoProntoEvent> context)
    {
        var mensagem = context.Message;
        _logger.LogInformation("📦 [Logística] Pedido {PedidoId} pronto. Iniciando processo de alocação...", mensagem.PedidoId);

        // 1. Idempotência: Evita duplicidade
        var entregaExistente = await _entregaRepository.ObterPorPedidoIdAsync(mensagem.PedidoId);
        if (entregaExistente != null)
        {
            _logger.LogWarning("⚠️ Entrega para o pedido {PedidoId} já existe. Ignorando.", mensagem.PedidoId);
            return;
        }

        // 2. Criação da Entidade de Domínio (Status Inicial: 0-Criada)
        var novaEntrega = new Entrega(
            pedidoId: mensagem.PedidoId,
            enderecoDestino: mensagem.EnderecoEntrega,
            valorFrete: 10.00m
        );

        // 3. ALOCAÇÃO AUTOMÁTICA (Matching)
        // Busca a Ana Ciclista ou o Carlos Motoboy (Status 1 e Ativo 1)
        var entregadorDisponivel = await _entregadorRepository.ObterPrimeiroDisponivelAsync();

        if (entregadorDisponivel != null)
        {
            // Vincula o motoboy: Status da Entrega vai para 1-AguardandoEntregador
            // Status do Entregador vai para Ocupado
            novaEntrega.AlocarEntregador(entregadorDisponivel);

            _logger.LogInformation("🚀 Motoboy {Nome} alocado automaticamente para a entrega {EntregaId}",
                entregadorDisponivel.Nome, novaEntrega.Id);

            // Persiste a nova entrega (INSERT) e o status do motoboy (UPDATE)
            await _entregaRepository.AdicionarAsync(novaEntrega);
            await _entregadorRepository.AtualizarAsync(entregadorDisponivel);
        }
        else
        {
            // Se não houver ninguém, a entrega é criada mas fica "solteira" (Status 0)
            _logger.LogWarning("❌ Nenhum entregador disponível para o pedido {PedidoId}. A entrega ficará pendente.", mensagem.PedidoId);
            await _entregaRepository.AdicionarAsync(novaEntrega);
        }

        _logger.LogInformation("✅ Processo concluído para Entrega {EntregaId}. Status Final: {Status}",
            novaEntrega.Id, novaEntrega.Status);
    }
}