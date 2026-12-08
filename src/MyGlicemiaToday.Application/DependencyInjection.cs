using Microsoft.Extensions.DependencyInjection;
using MyGlicemiaToday.Application.Afericoes;
using MyGlicemiaToday.Application.Dashboard;
using MyGlicemiaToday.Application.Pacientes;

namespace MyGlicemiaToday.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<IPacienteUseCases, PacienteUseCases>();
        services.AddScoped<IAfericaoUseCases, AfericaoUseCases>();
        services.AddScoped<IDashboardUseCases, DashboardUseCases>();
        return services;
    }
}
