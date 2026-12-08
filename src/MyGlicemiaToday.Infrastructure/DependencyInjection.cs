using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using MyGlicemiaToday.Domain.Repositories;
using MyGlicemiaToday.Infrastructure.Persistence;
using MyGlicemiaToday.Infrastructure.Repositories;

namespace MyGlicemiaToday.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? "Data Source=myglicemia.db";

        services.AddDbContext<AppDbContext>(options =>
            options.UseSqlite(connectionString));

        services.AddScoped<IPacienteRepository, PacienteRepository>();
        services.AddScoped<IAfericaoGlicemiaRepository, AfericaoGlicemiaRepository>();

        return services;
    }
}
