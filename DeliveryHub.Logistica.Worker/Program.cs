using DeliveryHub.Logistica.Infrastructure.Extensions;
using DeliveryHub.Logistica.Worker.Consumers;
using MassTransit;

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

// Validação da Connection String antes de injetar os serviços
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

if (string.IsNullOrWhiteSpace(connectionString) || connectionString.Contains("VALOR_INJETADO"))
{
    throw new InvalidOperationException("ERRO FATAL: A ConnectionString 'DefaultConnection' não foi encontrada.");
}

// O método AddInfrastructureServices lê a 'DefaultConnection' do ambiente
builder.Services.AddInfrastructureServices(builder.Configuration);

// =========================================================================
// 2. CONFIGURAÇÃO DO MASSTRANSIT (RABBITMQ)
// =========================================================================
builder.Services.AddMassTransit(x =>
{
    // Registra o Consumer que ouve quando o pedido está pronto na cozinha
    x.AddConsumer<PedidoProntoConsumer>();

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

        // Configuração da Fila Específica
        // Define explicitamente o nome da fila para facilitar monitoramento
        cfg.ReceiveEndpoint("logistica-pedido-pronto-fila", e =>
        {
            e.ConfigureConsumer<PedidoProntoConsumer>(context);

            // Resiliência: Tenta processar 3 vezes com intervalo de 5s
            e.UseMessageRetry(r => r.Interval(3, TimeSpan.FromSeconds(5)));
        });
    });
});

var host = builder.Build();
host.Run();