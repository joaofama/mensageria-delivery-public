using DeliveryHub.Cozinha.Application.Handlers;
using DeliveryHub.Cozinha.Domain.Interfaces;
using DeliveryHub.Cozinha.Infrastructure.Data;
using DeliveryHub.Cozinha.Infrastructure.Repositories;
using DeliveryHub.Cozinha.Worker.Consumers;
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
// 1. INFRAESTRUTURA (BANCO DE DADOS E REPOSITÓRIOS)
// =========================================================================

// Validação da Connection String
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

if (string.IsNullOrWhiteSpace(connectionString) || connectionString.Contains("VALOR_INJETADO"))
{
    throw new InvalidOperationException("ERRO FATAL: A ConnectionString 'DefaultConnection' não foi encontrada.");
}

builder.Services.AddDbContext<CozinhaDbContext>(options =>
    options.UseSqlServer(connectionString));

builder.Services.AddScoped<ICozinhaRepository, CozinhaRepository>();

// Registro do MediatR
builder.Services.AddMediatR(cfg =>
    cfg.RegisterServicesFromAssembly(typeof(ReceberPedidoPagoHandler).Assembly));

// =========================================================================
// 2. MASSTRANSIT (RABBITMQ)
// =========================================================================
builder.Services.AddMassTransit(x =>
{
    // Registra o consumidor
    x.AddConsumer<ReceberPedidoParaPreparoConsumer>();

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

        // Configura a fila específica da cozinha
        cfg.ReceiveEndpoint("cozinha-pagamento-confirmado", e =>
        {
            e.ConfigureConsumer<ReceberPedidoParaPreparoConsumer>(context);

            // Resiliência: Tenta processar 3 vezes antes de desistir
            e.UseMessageRetry(r => r.Interval(3, TimeSpan.FromSeconds(5)));
        });
    });
});

var host = builder.Build();
host.Run();