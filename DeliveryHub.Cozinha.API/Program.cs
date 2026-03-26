using DeliveryHub.Cozinha.Application.Handlers;
using DeliveryHub.Cozinha.Domain.Interfaces;
using DeliveryHub.Cozinha.Infrastructure.Data;
using DeliveryHub.Cozinha.Infrastructure.Repositories;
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
// 1. PERSISTÊNCIA E REPOSITÓRIOS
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

// =========================================================================
// 2. MASSTRANSIT (RABBITMQ)
// =========================================================================
builder.Services.AddMassTransit(x =>
{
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
// 3. MEDIATR
// =========================================================================
builder.Services.AddMediatR(cfg => {
    cfg.RegisterServicesFromAssembly(typeof(ObterFilaCozinhaQuery).Assembly);
});

// =========================================================================
// 4. CONFIGURAÇÃO DE API E CORS
// =========================================================================
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddCors(options =>
{
    options.AddPolicy("ReactApp", policy =>
    {
        policy.WithOrigins("http://localhost:3000")
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

var app = builder.Build();

// =========================================================================
// 5. MIDDLEWARES
// =========================================================================
app.UseCors("ReactApp");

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