using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using MyGlicemiaToday.Contracts.Afericoes;
using MyGlicemiaToday.Contracts.Dashboard;
using MyGlicemiaToday.Contracts.Enums;
using MyGlicemiaToday.Contracts.Pacientes;
using MyGlicemiaToday.Infrastructure.Persistence;

namespace MyGlicemiaToday.IntegrationTests;

public sealed class GlicemiaApiIntegrationTests : IClassFixture<GlicemiaApiFactory>
{
    private readonly HttpClient _client;

    public GlicemiaApiIntegrationTests(GlicemiaApiFactory factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task FluxoCompleto_CriarPacienteRegistrarMultiplasAfericoesEAgruparPorDia()
    {
        var criarResp = await _client.PostAsJsonAsync("/api/pacientes", new CriarPacienteRequest(
            "Paciente Integração",
            new DateOnly(1990, 6, 15),
            TipoPerfilDto.Tipo2,
            70,
            140,
            "Teste de integração SQLite"));

        Assert.Equal(HttpStatusCode.Created, criarResp.StatusCode);
        var paciente = await criarResp.Content.ReadFromJsonAsync<PacienteResumoDto>();
        Assert.NotNull(paciente);

        var hoje = DateTimeOffset.Now;
        var a1 = await _client.PostAsJsonAsync("/api/afericoes",
            new RegistrarAfericaoRequest(paciente.Id, 92, hoje.AddHours(-4), MomentoAfericaoDto.Jejum));
        var a2 = await _client.PostAsJsonAsync("/api/afericoes",
            new RegistrarAfericaoRequest(paciente.Id, 148, hoje.AddHours(-2), MomentoAfericaoDto.PosRefeicao));
        var a3 = await _client.PostAsJsonAsync("/api/afericoes",
            new RegistrarAfericaoRequest(paciente.Id, 112, hoje.AddDays(-1), MomentoAfericaoDto.AntesDormir));

        Assert.Equal(HttpStatusCode.Created, a1.StatusCode);
        Assert.Equal(HttpStatusCode.Created, a2.StatusCode);
        Assert.Equal(HttpStatusCode.Created, a3.StatusCode);

        var detalhe = await _client.GetFromJsonAsync<PacienteDetalheAgrupadoDto>($"/api/pacientes/{paciente.Id}?dias=30");
        Assert.NotNull(detalhe);
        Assert.Equal(3, detalhe.ResumoPeriodo.TotalAfericoes);
        Assert.Equal(2, detalhe.DiasAgrupados.Count);
        Assert.Equal(2, detalhe.DiasAgrupados[0].Afericoes.Count);

        var dashboard = await _client.GetFromJsonAsync<DashboardResumoDto>("/api/dashboard");
        Assert.NotNull(dashboard);
        Assert.True(dashboard.TotalPacientes >= 1);
    }
}

public sealed class GlicemiaApiFactory : WebApplicationFactory<Program>, IAsyncLifetime
{
    private readonly SqliteConnection _connection = new("Data Source=:memory:");

    public async Task InitializeAsync()
    {
        await _connection.OpenAsync();
        using var scope = Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        await db.Database.EnsureCreatedAsync();
    }

    async Task IAsyncLifetime.DisposeAsync()
    {
        await _connection.DisposeAsync();
        await base.DisposeAsync();
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");
        builder.ConfigureServices(services =>
        {
            services.RemoveAll<DbContextOptions<AppDbContext>>();
            services.AddDbContext<AppDbContext>(options => options.UseSqlite(_connection));
        });
    }
}
