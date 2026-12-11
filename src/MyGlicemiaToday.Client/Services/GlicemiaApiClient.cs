using System.Net.Http.Json;
using System.Text.Json;
using MyGlicemiaToday.Contracts.Afericoes;
using MyGlicemiaToday.Contracts.Dashboard;
using MyGlicemiaToday.Contracts.Enums;
using MyGlicemiaToday.Contracts.Localidades;
using MyGlicemiaToday.Contracts.Pacientes;
using MyGlicemiaToday.Contracts.Unidades;

namespace MyGlicemiaToday.Client.Services;

public sealed class GlicemiaApiClient(HttpClient http)
{
    public async Task<IReadOnlyList<EstadoDto>> ListarEstadosAsync(CancellationToken ct = default)
        => await http.GetFromJsonAsync<IReadOnlyList<EstadoDto>>("api/localidades/estados", ct) ?? [];

    public async Task<IReadOnlyList<CidadeDto>> ListarCidadesPorUfAsync(string uf, CancellationToken ct = default)
        => await http.GetFromJsonAsync<IReadOnlyList<CidadeDto>>($"api/localidades/estados/{Uri.EscapeDataString(uf)}/cidades", ct) ?? [];
    public async Task<IReadOnlyList<UnidadeSaudeDto>> ListarUnidadesAsync(CancellationToken ct = default)
        => await http.GetFromJsonAsync<IReadOnlyList<UnidadeSaudeDto>>("api/unidades", ct) ?? [];

    public async Task<(UnidadeSaudeDto? Data, string? Error)> CriarUnidadeAsync(
        CriarUnidadeSaudeRequest request,
        CancellationToken ct = default)
    {
        var response = await http.PostAsJsonAsync("api/unidades", request, ct);
        if (response.IsSuccessStatusCode)
            return (await response.Content.ReadFromJsonAsync<UnidadeSaudeDto>(ct), null);

        return (null, await ExtrairErroAsync(response, ct));
    }

    public async Task<(UnidadeSaudeDto? Data, string? Error)> AtualizarUnidadeAsync(
        Guid id,
        AtualizarUnidadeSaudeRequest request,
        CancellationToken ct = default)
    {
        var response = await http.PutAsJsonAsync($"api/unidades/{id}", request, ct);
        if (response.IsSuccessStatusCode)
            return (await response.Content.ReadFromJsonAsync<UnidadeSaudeDto>(ct), null);

        return (null, await ExtrairErroAsync(response, ct));
    }
    public async Task<DashboardResumoDto?> ObterDashboardAsync(CancellationToken ct = default)
        => await http.GetFromJsonAsync<DashboardResumoDto>("api/dashboard", ct);

    public async Task<IReadOnlyList<PacienteResumoDto>> ListarPacientesAsync(CancellationToken ct = default)
        => await http.GetFromJsonAsync<IReadOnlyList<PacienteResumoDto>>("api/pacientes", ct) ?? [];

    public async Task<PacienteDetalheAgrupadoDto?> ObterPacienteDetalheAsync(
        Guid id,
        int dias = 30,
        MomentoAfericaoDto? momento = null,
        CancellationToken ct = default)
    {
        var url = $"api/pacientes/{id}?dias={dias}";
        if (momento.HasValue)
            url += $"&momento={(int)momento.Value}";

        return await http.GetFromJsonAsync<PacienteDetalheAgrupadoDto>(url, ct);
    }

    public async Task<(PacienteResumoDto? Data, string? Error)> CriarPacienteAsync(
        CriarPacienteRequest request,
        CancellationToken ct = default)
    {
        var response = await http.PostAsJsonAsync("api/pacientes", request, ct);
        if (response.IsSuccessStatusCode)
            return (await response.Content.ReadFromJsonAsync<PacienteResumoDto>(ct), null);

        return (null, await ExtrairErroAsync(response, ct));
    }

    public async Task<(PacienteResumoDto? Data, string? Error)> AtualizarPacienteAsync(
        Guid id,
        AtualizarPacienteRequest request,
        CancellationToken ct = default)
    {
        var response = await http.PutAsJsonAsync($"api/pacientes/{id}", request, ct);
        if (response.IsSuccessStatusCode)
            return (await response.Content.ReadFromJsonAsync<PacienteResumoDto>(ct), null);

        return (null, await ExtrairErroAsync(response, ct));
    }

    public async Task<string?> RemoverPacienteAsync(Guid id, CancellationToken ct = default)
    {
        var response = await http.DeleteAsync($"api/pacientes/{id}", ct);
        return response.IsSuccessStatusCode ? null : await ExtrairErroAsync(response, ct);
    }

    public async Task<(AfericaoDto? Data, string? Error)> RegistrarAfericaoAsync(
        RegistrarAfericaoRequest request,
        CancellationToken ct = default)
    {
        var response = await http.PostAsJsonAsync("api/afericoes", request, ct);
        if (response.IsSuccessStatusCode)
            return (await response.Content.ReadFromJsonAsync<AfericaoDto>(ct), null);

        return (null, await ExtrairErroAsync(response, ct));
    }

    public async Task<string?> RemoverAfericaoAsync(Guid id, CancellationToken ct = default)
    {
        var response = await http.DeleteAsync($"api/afericoes/{id}", ct);
        return response.IsSuccessStatusCode ? null : await ExtrairErroAsync(response, ct);
    }

    public async Task<(byte[]? Bytes, string? ContentType, string? FileName, string? Error)> BaixarRelatorioAsync(
        Guid pacienteId,
        string formato,
        int dias,
        MomentoAfericaoDto? momento = null,
        bool mascararNome = false,
        CancellationToken ct = default)
    {
        var url = $"api/pacientes/{pacienteId}/exportar/{formato}?dias={dias}&mascararNome={mascararNome.ToString().ToLowerInvariant()}";
        if (momento.HasValue)
            url += $"&momento={(int)momento.Value}";

        var response = await http.GetAsync(url, ct);
        if (!response.IsSuccessStatusCode)
            return (null, null, null, await ExtrairErroAsync(response, ct));

        var bytes = await response.Content.ReadAsByteArrayAsync(ct);
        var contentType = response.Content.Headers.ContentType?.MediaType ?? "application/octet-stream";
        var fileName = response.Content.Headers.ContentDisposition?.FileNameStar
            ?? response.Content.Headers.ContentDisposition?.FileName?.Trim('"')
            ?? $"relatorio-glicemia.{(formato == "excel" ? "xlsx" : "pdf")}";

        return (bytes, contentType, fileName, null);
    }

    public async Task<(byte[]? Bytes, string? ContentType, string? FileName, string? Error)> BaixarMapaMensalAmgcAsync(
        Guid pacienteId,
        int ano,
        int mes,
        string? unidade,
        string? prontuario,
        bool mascararNome = false,
        CancellationToken ct = default)
    {
        var query = new List<string>
        {
            $"ano={ano}",
            $"mes={mes}",
            $"mascararNome={mascararNome.ToString().ToLowerInvariant()}"
        };
        if (!string.IsNullOrWhiteSpace(unidade))
            query.Add($"unidade={Uri.EscapeDataString(unidade.Trim())}");
        if (!string.IsNullOrWhiteSpace(prontuario))
            query.Add($"prontuario={Uri.EscapeDataString(prontuario.Trim())}");

        var url = $"api/pacientes/{pacienteId}/exportar/amgc-pdf?{string.Join("&", query)}";
        var response = await http.GetAsync(url, ct);
        if (!response.IsSuccessStatusCode)
            return (null, null, null, await ExtrairErroAsync(response, ct));

        var bytes = await response.Content.ReadAsByteArrayAsync(ct);
        var contentType = response.Content.Headers.ContentType?.MediaType ?? "application/pdf";
        var fileName = response.Content.Headers.ContentDisposition?.FileNameStar
            ?? response.Content.Headers.ContentDisposition?.FileName?.Trim('"')
            ?? $"mapa-amgc-{ano}{mes:00}.pdf";

        return (bytes, contentType, fileName, null);
    }

    private static async Task<string> ExtrairErroAsync(HttpResponseMessage response, CancellationToken ct)
    {
        try
        {
            var json = await response.Content.ReadFromJsonAsync<JsonElement>(ct);
            if (json.TryGetProperty("error", out var err))
                return err.GetString() ?? "Erro ao processar requisição.";
        }
        catch
        {
            // Ignora falha ao ler JSON de erro
        }

        return $"Erro HTTP {(int)response.StatusCode}.";
    }
}
