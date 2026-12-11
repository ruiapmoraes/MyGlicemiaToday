using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using MyGlicemiaToday.Application.Export;
using MyGlicemiaToday.Application.Localidades;
using MyGlicemiaToday.Domain.Repositories;
using MyGlicemiaToday.Infrastructure.Export;
using MyGlicemiaToday.Infrastructure.ExternalServices;
using MyGlicemiaToday.Infrastructure.Persistence;
using MyGlicemiaToday.Infrastructure.Repositories;

namespace MyGlicemiaToday.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var provider = configuration["DatabaseProvider"] ?? "Sqlite";
        var connectionString = configuration.GetConnectionString("DefaultConnection");

        services.AddDbContext<AppDbContext>(options =>
        {
            if (provider.Equals("PostgreSQL", StringComparison.OrdinalIgnoreCase) ||
                provider.Equals("Postgres", StringComparison.OrdinalIgnoreCase))
            {
                options.UseNpgsql(connectionString
                    ?? "Host=localhost;Port=5432;Database=myglicemia;Username=postgres;Password=postgres");
            }
            else
            {
                options.UseSqlite(connectionString ?? "Data Source=myglicemia.db");
            }
        });

        services.AddScoped<IUnidadeSaudeRepository, UnidadeSaudeRepository>();
        services.AddScoped<IPacienteRepository, PacienteRepository>();
        services.AddScoped<IAfericaoGlicemiaRepository, AfericaoGlicemiaRepository>();
        services.AddScoped<IPacienteExportService, PacienteExportService>();

        services.AddMemoryCache();
        services.AddHttpClient<ILocalidadesService, IbgeLocalidadesService>(client =>
        {
            client.BaseAddress = new Uri("https://servicodados.ibge.gov.br/api/v1/localidades/");
            client.Timeout = TimeSpan.FromSeconds(8);
        });

        return services;
    }
}
