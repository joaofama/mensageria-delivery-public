using DeliveryHub.Pedidos.Application.Handlers;
using DeliveryHub.Pedidos.Domain.Interfaces;
using DeliveryHub.Pedidos.Infrastructure.Data;
using DeliveryHub.Pedidos.Infrastructure.Repositories;
using DeliveryHub.Pedidos.Worker.Consumers;
using MassTransit;
using Microsoft.EntityFrameworkCore;

var builder = Host.CreateApplicationBuilder(args);

// =========================================================================
// FUNÇÃO AUXILIAR DE VALIDAÇÃO (FAIL FAST)
// =========================================================================
string GetRequiredConfig(IConfiguration config, string key)
{
    var value = config[key];
    if (string.IsNullOrWhiteSpace(value) || value.Contains("VALOR_INJETADO"))
    {
        throw new InvalidOperationException($"ERRO FATAL: A configuração '{key}' não foi fornecida nas variáveis de ambiente do Docker.");
    }
    return value;
}

// =========================================================================
// 1. CONFIGURAÇÃO DE INFRAESTRUTURA
// =========================================================================

// Validação da Connection String
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

if (string.IsNullOrWhiteSpace(connectionString) || connectionString.Contains("VALOR_INJETADO"))
{
    throw new InvalidOperationException("ERRO FATAL: A ConnectionString 'DefaultConnection' não foi encontrada.");
}

// Configuração do Entity Framework Core
builder.Services.AddDbContext<PedidosDbContext>(options =>
    options.UseSqlServer(connectionString));

builder.Services.AddScoped<IPedidoRepository, PedidoRepository>();

// Configuração do MediatR
builder.Services.AddMediatR(cfg =>
    cfg.RegisterServicesFromAssembly(typeof(AtualizarStatusPedidoPagoHandler).Assembly));

// =========================================================================
// 2. CONFIGURAÇÃO DO MASSTRANSIT (RABBITMQ)
// =========================================================================
builder.Services.AddMassTransit(x =>
{
    // Consumer 1: Ouve apenas quando o pagamento é confirmado
    x.AddConsumer<AtualizarStatusPedidoPagoConsumer>();

    // Consumer 2 (NOVO): Ouve eventos de Cozinha e Logística para atualizar o status geral
    x.AddConsumer<AcompanhamentoPedidoConsumer>();

    x.UsingRabbitMq((context, cfg) =>
    {
        // Obtém configurações obrigatórias do Docker
        var rabbitHost = GetRequiredConfig(builder.Configuration, "RabbitMq:Host");
        var rabbitUser = GetRequiredConfig(builder.Configuration, "RabbitMq:Username");
        var rabbitPass = GetRequiredConfig(builder.Configuration, "RabbitMq:Password");

        cfg.Host(rabbitHost, "/", h =>
        {
            h.Username(rabbitUser);
            h.Password(rabbitPass);
        });

        // =============================================================
        // Fila 1: Processamento de Pagamento (Existente)
        // =============================================================
        cfg.ReceiveEndpoint("pedidos-pagamento-confirmado-fila", e =>
        {
            e.ConfigureConsumer<AtualizarStatusPedidoPagoConsumer>(context);
            e.UseMessageRetry(r => r.Interval(3, TimeSpan.FromSeconds(5)));
        });

        // =============================================================
        // Fila 2: Acompanhamento de Ciclo de Vida (NOVA)
        // Escuta: EmPreparo, Pronto, EmTransporte, Entregue
        // =============================================================
        cfg.ReceiveEndpoint("pedidos-acompanhamento-geral", e =>
        {
            e.ConfigureConsumer<AcompanhamentoPedidoConsumer>(context);
            e.UseMessageRetry(r => r.Interval(3, TimeSpan.FromSeconds(5)));
        });
    });
});

var host = builder.Build();
host.Run();