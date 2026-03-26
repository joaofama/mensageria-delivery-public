using DeliveryHub.Pedidos.Domain.Interfaces;
using DeliveryHub.Pedidos.Infrastructure.Data;
using DeliveryHub.Pedidos.Infrastructure.Repositories;
using MassTransit;
using Microsoft.EntityFrameworkCore;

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
// 1. CONFIGURAÇÃO DOS SERVIÇOS
// =========================================================================

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// REGISTRO DO DBCONTEXT (Entity Framework)
// Validamos se a ConnectionString existe antes de configurar o contexto
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

if (string.IsNullOrWhiteSpace(connectionString) || connectionString.Contains("VALOR_INJETADO"))
{
    throw new InvalidOperationException("ERRO FATAL: A ConnectionString 'DefaultConnection' não foi encontrada.");
}

builder.Services.AddDbContext<PedidosDbContext>(options =>
    options.UseSqlServer(connectionString));

// REGISTRO DO REPOSITÓRIO
builder.Services.AddScoped<IPedidoRepository, PedidoRepository>();

// REGISTRO DO MEDIATR
builder.Services.AddMediatR(cfg =>
{
    cfg.RegisterServicesFromAssembly(typeof(DeliveryHub.Pedidos.Application.Commands.CriarPedidoCommand).Assembly);
});

// REGISTRO DO MASSTRANSIT (RABBITMQ)
builder.Services.AddMassTransit(x =>
{
    x.UsingRabbitMq((context, cfg) =>
    {
        // Obtém configurações obrigatórias do Docker
        var rabbitHost = GetRequiredConfig(builder.Configuration, "RabbitMq:Host");
        var rabbitUser = GetRequiredConfig(builder.Configuration, "RabbitMq:Username");
        var rabbitPass = GetRequiredConfig(builder.Configuration, "RabbitMq:Password");

        // Configura o host apontando para o container (ex: deliveryhub.rabbit)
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
// 2. MIDDLEWARES
// =========================================================================

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Comentado para evitar problemas de porta interna no Docker (8080 vs 443)
// app.UseHttpsRedirection();

app.UseAuthorization();
app.MapControllers();

app.Run();