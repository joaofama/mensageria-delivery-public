using DeliveryHub.Pagamentos.Application.Handlers;
using DeliveryHub.Pagamentos.Application.Services.FormasPagamento;
using DeliveryHub.Pagamentos.Domain.Interfaces;
using DeliveryHub.Pagamentos.Infrastructure.Data;
using DeliveryHub.Pagamentos.Infrastructure.Repositories;
using DeliveryHub.Pagamentos.Worker.Consumers;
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
// 1. BANCO DE DADOS (EF CORE)
// =========================================================================

// Validação da Connection String
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

if (string.IsNullOrWhiteSpace(connectionString) || connectionString.Contains("VALOR_INJETADO"))
{
    throw new InvalidOperationException("ERRO FATAL: A ConnectionString 'DefaultConnection' não foi encontrada.");
}

builder.Services.AddDbContext<PagamentosDbContext>(options =>
    options.UseSqlServer(connectionString));

// =========================================================================
// 2. INJEÇÃO DE DEPENDÊNCIA (DI)
// =========================================================================

builder.Services.AddScoped<IPagamentoRepository, PagamentoRepository>();

// Registro Automático de Formas de Pagamento (Strategy Pattern)
// Excelente implementação! Mantida integralmente.
var assembly = typeof(IFormaPagamento).Assembly;
var classes = assembly.GetTypes()
    .Where(t => typeof(IFormaPagamento).IsAssignableFrom(t) && !t.IsInterface && !t.IsAbstract);

foreach (var tipo in classes)
{
    builder.Services.AddScoped(typeof(IFormaPagamento), tipo);
}

// =========================================================================
// 3. MEDIATR
// =========================================================================
builder.Services.AddMediatR(cfg =>
{
    cfg.RegisterServicesFromAssembly(typeof(ProcessarPagamentoCommandHandler).Assembly);
});

// =========================================================================
// 4. MASSTRANSIT (RABBITMQ)
// =========================================================================
builder.Services.AddMassTransit(x =>
{
    // Registra o consumidor que vai escutar quando um pedido for criado
    x.AddConsumer<PedidoCriadoConsumer>();

    x.UsingRabbitMq((context, cfg) =>
    {
        // Obtém configurações obrigatórias do Docker (sem fallback para localhost)
        var rabbitHost = GetRequiredConfig(builder.Configuration, "RabbitMq:Host");
        var rabbitUser = GetRequiredConfig(builder.Configuration, "RabbitMq:Username");
        var rabbitPass = GetRequiredConfig(builder.Configuration, "RabbitMq:Password");

        cfg.Host(rabbitHost, "/", h =>
        {
            h.Username(rabbitUser);
            h.Password(rabbitPass);
        });

        // Configuração da Fila
        // ATENÇÃO: Certifique-se de que a API de PEDIDOS está publicando para esta fila exata.
        cfg.ReceiveEndpoint("pedido-criado-fila", e =>
        {
            e.ConfigureConsumer<PedidoCriadoConsumer>(context);

            // Resiliência: Tenta 3 vezes com intervalo de 5s
            e.UseMessageRetry(r => r.Interval(3, TimeSpan.FromSeconds(5)));
        });
    });
});

var host = builder.Build();
host.Run();