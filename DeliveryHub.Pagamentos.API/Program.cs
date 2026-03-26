using DeliveryHub.Pagamentos.Application.Commands;
using DeliveryHub.Pagamentos.Domain.Interfaces;
using DeliveryHub.Pagamentos.Infrastructure.Data;
using DeliveryHub.Pagamentos.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using MassTransit;

var builder = WebApplication.CreateBuilder(args);

// =========================================================================
// FUNÇÃO AUXILIAR DE VALIDAÇÃO (BLINDAGEM)
// =========================================================================
string GetRequiredConfig(IConfiguration config, string key)
{
    var value = config[key];
    // Verifica se está vazio ou se ainda é o placeholder do JSON
    if (string.IsNullOrWhiteSpace(value) || value.Contains("VALOR_INJETADO"))
    {
        throw new InvalidOperationException($"ERRO FATAL: A configuração '{key}' não foi fornecida nas variáveis de ambiente do Docker.");
    }
    return value;
}

// =========================================================================
// 1. PERSISTÊNCIA (BANCO DE DADOS)
// =========================================================================

// Validação explícita da Connection String antes de tentar conectar
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

if (string.IsNullOrWhiteSpace(connectionString) || connectionString.Contains("VALOR_INJETADO"))
{
    throw new InvalidOperationException("ERRO FATAL: A ConnectionString 'DefaultConnection' não foi encontrada.");
}

builder.Services.AddDbContext<PagamentosDbContext>(options =>
    options.UseSqlServer(connectionString));

// =========================================================================
// 2. INJEÇÃO DE DEPENDÊNCIA E MEDIATR
// =========================================================================
builder.Services.AddScoped<IPagamentoRepository, PagamentoRepository>();

builder.Services.AddMediatR(cfg =>
    cfg.RegisterServicesFromAssembly(typeof(ConfirmarPagamentoCommand).Assembly));

// =========================================================================
// 3. MASSTRANSIT (MENSAGERIA)
// =========================================================================
builder.Services.AddMassTransit(x =>
{
    // A API de Pagamentos PUBLICA eventos, mas também pode CONSUMIR (se necessário)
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

        cfg.ConfigureEndpoints(context);
    });
});

// =========================================================================
// 4. CONFIGURAÇÕES DE API E CORS
// =========================================================================
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// CORS: Útil se você for testar direto via Front-end sem passar pelo BFF.
// No fluxo oficial (Front -> BFF -> API), o CORS é tratado no BFF.
builder.Services.AddCors(options =>
{
    options.AddPolicy("DefaultPolicy", policy =>
    {
        policy.WithOrigins("http://localhost:3000") // React/Next.js
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

var app = builder.Build();

// =========================================================================
// PIPELINE DE EXECUÇÃO
// =========================================================================

app.UseCors("DefaultPolicy");

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// ATENÇÃO: No Docker interno, rodamos em HTTP (8080).
// Ativar HTTPS Redirection pode causar erros de porta fechada.
// app.UseHttpsRedirection();

app.UseAuthorization();
app.MapControllers();

app.Run();