using System.Globalization;
using System.Net.Http.Json;
using Microsoft.Extensions.Caching.Memory;
using MyGlicemiaToday.Application.Localidades;
using MyGlicemiaToday.Contracts.Localidades;

namespace MyGlicemiaToday.Infrastructure.ExternalServices;

public sealed class IbgeLocalidadesService(HttpClient httpClient, IMemoryCache cache) : ILocalidadesService
{
    private const string EstadosCacheKey = "ibge_estados";
    private static readonly TimeSpan CacheDuration = TimeSpan.FromHours(24);
    private static readonly CultureInfo PtBr = CultureInfo.GetCultureInfo("pt-BR");

    public async Task<IReadOnlyList<EstadoDto>> ListarEstadosAsync(CancellationToken cancellationToken = default)
    {
        if (cache.TryGetValue<IReadOnlyList<EstadoDto>>(EstadosCacheKey, out var cached) && cached is not null)
            return cached;

        try
        {
            var response = await httpClient.GetFromJsonAsync<List<IbgeEstadoResponse>>(
                "https://servicodados.ibge.gov.br/api/v1/localidades/estados?orderBy=nome",
                cancellationToken);

            if (response is { Count: > 0 })
            {
                var estados = response
                    .Select(e => new EstadoDto(e.Sigla, e.Nome))
                    .ToList();

                cache.Set(EstadosCacheKey, (IReadOnlyList<EstadoDto>)estados, CacheDuration);
                return estados;
            }
        }
        catch
        {
            // Tenta BrasilAPI abaixo
        }

        try
        {
            var brasilApi = await httpClient.GetFromJsonAsync<List<BrasilApiEstadoResponse>>(
                "https://brasilapi.com.br/api/ibge/uf/v1",
                cancellationToken);

            if (brasilApi is { Count: > 0 })
            {
                var estados = brasilApi
                    .OrderBy(e => e.Nome)
                    .Select(e => new EstadoDto(e.Sigla, e.Nome))
                    .ToList();

                cache.Set(EstadosCacheKey, (IReadOnlyList<EstadoDto>)estados, CacheDuration);
                return estados;
            }
        }
        catch
        {
            // Fallback offline abaixo
        }

        return EstadosFallback;
    }

    public async Task<IReadOnlyList<CidadeDto>> ListarCidadesPorUfAsync(
        string uf,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(uf))
            return [];

        var ufNormalizada = uf.Trim().ToUpperInvariant();
        if (ufNormalizada.Length != 2)
            return [];

        var cacheKey = $"ibge_cidades_{ufNormalizada}";
        if (cache.TryGetValue<IReadOnlyList<CidadeDto>>(cacheKey, out var cached) && cached is not null)
            return cached;

        try
        {
            var response = await httpClient.GetFromJsonAsync<List<IbgeMunicipioResponse>>(
                $"https://servicodados.ibge.gov.br/api/v1/localidades/estados/{ufNormalizada}/municipios?orderBy=nome",
                cancellationToken);

            if (response is { Count: > 0 })
            {
                var cidades = response
                    .Select(m => new CidadeDto(m.Nome))
                    .ToList();

                cache.Set(cacheKey, (IReadOnlyList<CidadeDto>)cidades, CacheDuration);
                return cidades;
            }
        }
        catch
        {
            // Fallback para BrasilAPI abaixo
        }

        try
        {
            var brasilApi = await httpClient.GetFromJsonAsync<List<BrasilApiMunicipioResponse>>(
                $"https://brasilapi.com.br/api/ibge/municipios/v1/{ufNormalizada}",
                cancellationToken);

            if (brasilApi is { Count: > 0 })
            {
                var cidades = brasilApi
                    .Select(m => new CidadeDto(FormatarNomeCidade(m.Nome)))
                    .OrderBy(c => c.Nome, StringComparer.Create(PtBr, ignoreCase: true))
                    .ToList();

                cache.Set(cacheKey, (IReadOnlyList<CidadeDto>)cidades, CacheDuration);
                return cidades;
            }
        }
        catch
        {
            // Retorna vazio em caso de indisponibilidade externa (campo aceita digitação manual)
        }

        return [];
    }

    private static string FormatarNomeCidade(string nome)
    {
        if (string.IsNullOrWhiteSpace(nome))
            return string.Empty;

        var palavras = nome.Trim().ToLower(PtBr).Split(' ', StringSplitOptions.RemoveEmptyEntries);
        for (var i = 0; i < palavras.Length; i++)
        {
            if (i > 0 && palavras[i] is "da" or "de" or "do" or "das" or "dos" or "e")
                continue;

            palavras[i] = PtBr.TextInfo.ToTitleCase(palavras[i]);
        }

        return string.Join(' ', palavras);
    }

    private sealed record IbgeEstadoResponse(int Id, string Sigla, string Nome);
    private sealed record IbgeMunicipioResponse(int Id, string Nome);
    private sealed record BrasilApiEstadoResponse(int Id, string Sigla, string Nome);
    private sealed record BrasilApiMunicipioResponse(string Nome);

    private static readonly IReadOnlyList<EstadoDto> EstadosFallback =
    [
        new("AC", "Acre"), new("AL", "Alagoas"), new("AP", "Amapá"), new("AM", "Amazonas"),
        new("BA", "Bahia"), new("CE", "Ceará"), new("DF", "Distrito Federal"), new("ES", "Espírito Santo"),
        new("GO", "Goiás"), new("MA", "Maranhão"), new("MT", "Mato Grosso"), new("MS", "Mato Grosso do Sul"),
        new("MG", "Minas Gerais"), new("PA", "Pará"), new("PB", "Paraíba"), new("PR", "Paraná"),
        new("PE", "Pernambuco"), new("PI", "Piauí"), new("RJ", "Rio de Janeiro"), new("RN", "Rio Grande do Norte"),
        new("RS", "Rio Grande do Sul"), new("RO", "Rondônia"), new("RR", "Roraima"), new("SC", "Santa Catarina"),
        new("SP", "São Paulo"), new("SE", "Sergipe"), new("TO", "Tocantins")
    ];
}
