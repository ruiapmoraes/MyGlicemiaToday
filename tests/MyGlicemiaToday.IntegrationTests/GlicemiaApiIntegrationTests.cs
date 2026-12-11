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

        var dataAtual = DateTime.Today;
        var hoje = new DateTimeOffset(dataAtual.Year, dataAtual.Month, dataAtual.Day, 14, 0, 0, TimeZoneInfo.Local.GetUtcOffset(dataAtual));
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

        var excelResp = await _client.GetAsync($"/api/pacientes/{paciente.Id}/exportar/excel?dias=30");
        Assert.Equal(HttpStatusCode.OK, excelResp.StatusCode);
        Assert.Equal("application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
            excelResp.Content.Headers.ContentType?.MediaType);
        Assert.Matches(@"glicemia-paciente-integração-\d{8}-\d{6}\.xlsx",
            excelResp.Content.Headers.ContentDisposition?.FileNameStar ?? excelResp.Content.Headers.ContentDisposition?.FileName ?? "");
        var excelBytes = await excelResp.Content.ReadAsByteArrayAsync();
        Assert.True(excelBytes.Length > 100);
        Assert.Equal((byte)'P', excelBytes[0]);
        Assert.Equal((byte)'K', excelBytes[1]);

        var pdfResp = await _client.GetAsync($"/api/pacientes/{paciente.Id}/exportar/pdf?dias=30");
        Assert.Equal(HttpStatusCode.OK, pdfResp.StatusCode);
        Assert.Equal("application/pdf", pdfResp.Content.Headers.ContentType?.MediaType);
        Assert.Matches(@"glicemia-paciente-integração-\d{8}-\d{6}\.pdf",
            pdfResp.Content.Headers.ContentDisposition?.FileNameStar ?? pdfResp.Content.Headers.ContentDisposition?.FileName ?? "");
        var pdfBytes = await pdfResp.Content.ReadAsByteArrayAsync();
        Assert.True(pdfBytes.Length > 100);
        Assert.StartsWith("%PDF-", System.Text.Encoding.ASCII.GetString(pdfBytes, 0, 5));

        var amgcResp = await _client.GetAsync(
            $"/api/pacientes/{paciente.Id}/exportar/amgc-pdf?ano={hoje.Year}&mes={hoje.Month}&unidade=UBS%20Central&prontuario=78927");
        Assert.Equal(HttpStatusCode.OK, amgcResp.StatusCode);
        Assert.Equal("application/pdf", amgcResp.Content.Headers.ContentType?.MediaType);
        Assert.Matches($@"mapa-amgc-paciente-integração-{hoje.Year}{hoje.Month:00}-\d{{8}}-\d{{6}}\.pdf",
            amgcResp.Content.Headers.ContentDisposition?.FileNameStar ?? amgcResp.Content.Headers.ContentDisposition?.FileName ?? "");
        var amgcBytes = await amgcResp.Content.ReadAsByteArrayAsync();
        Assert.True(amgcBytes.Length > 500);
        Assert.StartsWith("%PDF-", System.Text.Encoding.ASCII.GetString(amgcBytes, 0, 5));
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
