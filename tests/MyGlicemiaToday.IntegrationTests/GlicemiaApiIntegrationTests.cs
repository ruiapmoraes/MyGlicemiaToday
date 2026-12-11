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
using MyGlicemiaToday.Contracts.Localidades;
using MyGlicemiaToday.Contracts.Pacientes;
using MyGlicemiaToday.Contracts.Unidades;
using MyGlicemiaToday.Infrastructure.Persistence;

namespace MyGlicemiaToday.IntegrationTests;

public sealed class GlicemiaApiIntegrationTests : IClassFixture<GlicemiaApiFactory>
{
    private readonly GlicemiaApiFactory _factory;

    public GlicemiaApiIntegrationTests(GlicemiaApiFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task FluxoCompleto_ComMultiTenancy_DeveIsolarPacientesEntreUnidadesEExportarRelatorios()
    {
        using var client = _factory.CreateClient();

        var ubsAResp = await client.PostAsJsonAsync("/api/unidades",
            new CriarUnidadeSaudeRequest("UBS Centro Teste", "2078451", "Guarulhos", "SP"));
        var ubsBResp = await client.PostAsJsonAsync("/api/unidades",
            new CriarUnidadeSaudeRequest("UBS Vila Galvão Teste", "2079120", "Guarulhos", "SP"));

        Assert.Equal(HttpStatusCode.Created, ubsAResp.StatusCode);
        Assert.Equal(HttpStatusCode.Created, ubsBResp.StatusCode);

        var ubsA = await ubsAResp.Content.ReadFromJsonAsync<UnidadeSaudeDto>();
        var ubsB = await ubsBResp.Content.ReadFromJsonAsync<UnidadeSaudeDto>();
        Assert.NotNull(ubsA);
        Assert.NotNull(ubsB);

        // Tenant A
        using var clientA = _factory.CreateClient();
        clientA.DefaultRequestHeaders.Add("X-Tenant-Id", ubsA.Id.ToString());

        var criarResp = await clientA.PostAsJsonAsync("/api/pacientes", new CriarPacienteRequest(
            "Paciente Integração",
            new DateOnly(1990, 6, 15),
            TipoPerfilDto.Tipo2,
            70,
            140,
            "78927",
            "Teste de integração SQLite"));

        Assert.Equal(HttpStatusCode.Created, criarResp.StatusCode);
        var paciente = await criarResp.Content.ReadFromJsonAsync<PacienteResumoDto>();
        Assert.NotNull(paciente);
        Assert.Equal(ubsA.Id, paciente.UnidadeSaudeId);
        Assert.Equal("78927", paciente.Prontuario);

        var dataAtual = DateTime.Today;
        var hoje = new DateTimeOffset(dataAtual.Year, dataAtual.Month, dataAtual.Day, 14, 0, 0, TimeZoneInfo.Local.GetUtcOffset(dataAtual));
        var a1 = await clientA.PostAsJsonAsync("/api/afericoes",
            new RegistrarAfericaoRequest(paciente.Id, 92, hoje.AddHours(-4), MomentoAfericaoDto.Jejum));
        var a2 = await clientA.PostAsJsonAsync("/api/afericoes",
            new RegistrarAfericaoRequest(paciente.Id, 148, hoje.AddHours(-2), MomentoAfericaoDto.PosRefeicao));
        var a3 = await clientA.PostAsJsonAsync("/api/afericoes",
            new RegistrarAfericaoRequest(paciente.Id, 112, hoje.AddDays(-1), MomentoAfericaoDto.AntesDormir));

        Assert.Equal(HttpStatusCode.Created, a1.StatusCode);
        Assert.Equal(HttpStatusCode.Created, a2.StatusCode);
        Assert.Equal(HttpStatusCode.Created, a3.StatusCode);

        var detalhe = await clientA.GetFromJsonAsync<PacienteDetalheAgrupadoDto>($"/api/pacientes/{paciente.Id}?dias=30");
        Assert.NotNull(detalhe);
        Assert.Equal(3, detalhe.ResumoPeriodo.TotalAfericoes);
        Assert.Equal(2, detalhe.DiasAgrupados.Count);
        Assert.Equal(2, detalhe.DiasAgrupados[0].Afericoes.Count);

        var dashboardA = await clientA.GetFromJsonAsync<DashboardResumoDto>("/api/dashboard");
        Assert.NotNull(dashboardA);
        Assert.Equal(1, dashboardA.TotalPacientes);

        // Exportações
        var excelResp = await clientA.GetAsync($"/api/pacientes/{paciente.Id}/exportar/excel?dias=30");
        Assert.Equal(HttpStatusCode.OK, excelResp.StatusCode);
        Assert.Equal("application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
            excelResp.Content.Headers.ContentType?.MediaType);
        Assert.Matches(@"glicemia-paciente-integração-\d{8}-\d{6}\.xlsx",
            excelResp.Content.Headers.ContentDisposition?.FileNameStar ?? excelResp.Content.Headers.ContentDisposition?.FileName ?? "");
        var excelBytes = await excelResp.Content.ReadAsByteArrayAsync();
        Assert.True(excelBytes.Length > 100);
        Assert.Equal((byte)'P', excelBytes[0]);
        Assert.Equal((byte)'K', excelBytes[1]);

        var pdfResp = await clientA.GetAsync($"/api/pacientes/{paciente.Id}/exportar/pdf?dias=30");
        Assert.Equal(HttpStatusCode.OK, pdfResp.StatusCode);
        Assert.Equal("application/pdf", pdfResp.Content.Headers.ContentType?.MediaType);
        var pdfBytes = await pdfResp.Content.ReadAsByteArrayAsync();
        Assert.True(pdfBytes.Length > 100);
        Assert.StartsWith("%PDF-", System.Text.Encoding.ASCII.GetString(pdfBytes, 0, 5));

        var amgcResp = await clientA.GetAsync(
            $"/api/pacientes/{paciente.Id}/exportar/amgc-pdf?ano={hoje.Year}&mes={hoje.Month}");
        Assert.Equal(HttpStatusCode.OK, amgcResp.StatusCode);
        Assert.Equal("application/pdf", amgcResp.Content.Headers.ContentType?.MediaType);
        var amgcBytes = await amgcResp.Content.ReadAsByteArrayAsync();
        Assert.True(amgcBytes.Length > 500);
        Assert.StartsWith("%PDF-", System.Text.Encoding.ASCII.GetString(amgcBytes, 0, 5));

        var pdfMascaradoResp = await clientA.GetAsync($"/api/pacientes/{paciente.Id}/exportar/pdf?dias=30&mascararNome=true");
        Assert.Equal(HttpStatusCode.OK, pdfMascaradoResp.StatusCode);
        var nomeArquivoMascarado = pdfMascaradoResp.Content.Headers.ContentDisposition?.FileNameStar
            ?? pdfMascaradoResp.Content.Headers.ContentDisposition?.FileName
            ?? "";
        Assert.DoesNotContain("paciente-integração", nomeArquivoMascarado, StringComparison.OrdinalIgnoreCase);

        // Isolamento de Tenant: UBS B não deve enxergar nem exportar paciente da UBS A
        using var clientB = _factory.CreateClient();
        clientB.DefaultRequestHeaders.Add("X-Tenant-Id", ubsB.Id.ToString());

        var listaB = await clientB.GetFromJsonAsync<IReadOnlyList<PacienteResumoDto>>("/api/pacientes");
        Assert.NotNull(listaB);
        Assert.Empty(listaB);

        var detalheBResp = await clientB.GetAsync($"/api/pacientes/{paciente.Id}?dias=30");
        Assert.Equal(HttpStatusCode.NotFound, detalheBResp.StatusCode);

        var amgcBResp = await clientB.GetAsync($"/api/pacientes/{paciente.Id}/exportar/amgc-pdf?ano={hoje.Year}&mes={hoje.Month}");
        Assert.Equal(HttpStatusCode.NotFound, amgcBResp.StatusCode);

        // Localidades (IBGE ou fallback offline dos 27 estados)
        var estados = await client.GetFromJsonAsync<IReadOnlyList<EstadoDto>>("/api/localidades/estados");
        Assert.NotNull(estados);
        Assert.Equal(27, estados.Count);
        Assert.Contains(estados, e => e.Sigla == "SP");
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
