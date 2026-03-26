using DeliveryHub.Logistica.Domain.Interfaces;
using DeliveryHub.Logistica.Infrastructure.Persistence;
using DeliveryHub.Logistica.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace DeliveryHub.Logistica.Infrastructure.Extensions;

public static class InfrastructureServiceRegistration
{
    public static IServiceCollection AddInfrastructureServices(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection");

        services.AddDbContext<LogisticaDbContext>(options =>
            options.UseSqlServer(connectionString));

        // Aqui adicionaremos os repositórios no próximo passo
        services.AddScoped<IEntregaRepository, EntregaRepository>();
        services.AddScoped<IEntregadorRepository, EntregadorRepository>();

        return services;
    }
}