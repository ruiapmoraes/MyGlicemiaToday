using Microsoft.JSInterop;
using MyGlicemiaToday.Contracts.Unidades;

namespace MyGlicemiaToday.Client.Services;

public sealed class TenantState
{
    private const string StorageKey = "myglicemia_tenant_id";

    public IReadOnlyList<UnidadeSaudeDto> Unidades { get; private set; } = [];
    public UnidadeSaudeDto? UnidadeAtual { get; private set; }
    public bool Inicializado { get; private set; }

    public event Action? OnChange;

    public async Task GarantirInicializadoAsync(GlicemiaApiClient api, IJSRuntime js)
    {
        if (Inicializado)
            return;

        await RecarregarAsync(api, js);
        Inicializado = true;
    }

    public async Task RecarregarAsync(GlicemiaApiClient api, IJSRuntime js)
    {
        Unidades = await api.ListarUnidadesAsync();
        if (Unidades.Count == 0)
        {
            UnidadeAtual = null;
            OnChange?.Invoke();
            return;
        }

        string? savedId = null;
        try
        {
            savedId = await js.InvokeAsync<string?>("localStorage.getItem", StorageKey);
        }
        catch
        {
            // Ignora se localStorage não estiver disponível
        }

        UnidadeSaudeDto? selecionada = null;
        if (Guid.TryParse(savedId, out var parsedId))
            selecionada = Unidades.FirstOrDefault(u => u.Id == parsedId);

        selecionada ??= Unidades.FirstOrDefault(u => u.Ativa) ?? Unidades[0];
        await DefinirUnidadeAsync(selecionada, js);
    }

    public async Task SelecionarPorIdAsync(Guid id, IJSRuntime js)
    {
        var unidade = Unidades.FirstOrDefault(u => u.Id == id);
        if (unidade is not null)
            await DefinirUnidadeAsync(unidade, js);
    }

    private async Task DefinirUnidadeAsync(UnidadeSaudeDto unidade, IJSRuntime js)
    {
        UnidadeAtual = unidade;
        try
        {
            await js.InvokeVoidAsync("localStorage.setItem", StorageKey, unidade.Id.ToString());
        }
        catch
        {
            // Ignora falha de localStorage
        }
        OnChange?.Invoke();
    }
}
