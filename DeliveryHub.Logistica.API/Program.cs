using DeliveryHub.Logistica.Application.Handlers;
using DeliveryHub.Logistica.Infrastructure.Extensions;
using MassTransit;

var builder = WebApplication.CreateBuilder(args);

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
// 1. CONFIGURAÇÃO DE SERVICES (DI)
// =========================================================================

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// --- VALIDAÇÃO DA CONNECTION STRING ---
// Mesmo usando Extension Method, validamos aqui para garantir que a config existe.
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

if (string.IsNullOrWhiteSpace(connectionString) || connectionString.Contains("VALOR_INJETADO"))
{
    throw new InvalidOperationException("ERRO FATAL: A ConnectionString 'DefaultConnection' não foi encontrada.");
}

// Injeção da Camada de Infraestrutura (Banco de Dados e Repositórios)
builder.Services.AddInfrastructureServices(builder.Configuration);

// Injeção do MediatR
builder.Services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(EntregaHandler).Assembly));

// =========================================================================
// 2. CONFIGURAÇÃO DO MASSTRANSIT (RABBITMQ)
// =========================================================================
builder.Services.AddMassTransit(x =>
{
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

        cfg.ConfigureEndpoints(context);
    });
});

var app = builder.Build();

// =========================================================================
// 3. PIPELINE DE REQUISIÇÃO HTTP
// =========================================================================

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Em ambiente Docker interno, rodamos em HTTP (8080).
// app.UseHttpsRedirection();

app.UseAuthorization();
app.MapControllers();

app.Run();