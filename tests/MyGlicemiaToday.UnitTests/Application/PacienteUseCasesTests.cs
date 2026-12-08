using MyGlicemiaToday.Application.Pacientes;
using MyGlicemiaToday.Contracts.Enums;
using MyGlicemiaToday.Domain.Entities;
using MyGlicemiaToday.Domain.Enums;
using MyGlicemiaToday.Domain.Repositories;

namespace MyGlicemiaToday.UnitTests.Application;

public sealed class PacienteUseCasesTests
{
    [Fact]
    public async Task ObterDetalheAgrupado_DeveAgruparMultiplasAfericoesPorDiaECalcularResumo()
    {
        var paciente = new Paciente("Carlos", new DateOnly(1980, 1, 10), TipoPerfilGlicemico.Tipo2, 70, 140);
        var hoje = new DateTimeOffset(2026, 12, 8, 0, 0, 0, TimeSpan.FromHours(-3));
        var ontem = hoje.AddDays(-1);

        // Hoje: 3 aferições (65 hipo, 110 meta, 200 hiper) -> média 125.0
        paciente.RegistrarAfericao(65, hoje.AddHours(7), MomentoAfericao.Jejum);
        paciente.RegistrarAfericao(110, hoje.AddHours(12), MomentoAfericao.PreRefeicao);
        paciente.RegistrarAfericao(200, hoje.AddHours(14), MomentoAfericao.PosRefeicao);

        // Ontem: 1 aferição (100 meta)
        paciente.RegistrarAfericao(100, ontem.AddHours(8), MomentoAfericao.Jejum);

        var repo = new InMemoryPacienteRepository([paciente]);
        var useCases = new PacienteUseCases(repo);

        var result = await useCases.ObterDetalheAgrupadoAsync(paciente.Id, dias: 30);

        Assert.True(result.IsSuccess);
        var detalhe = result.Value!;
        Assert.Equal(2, detalhe.DiasAgrupados.Count);
        Assert.Equal(4, detalhe.ResumoPeriodo.TotalAfericoes);
        Assert.Equal(50.0, detalhe.ResumoPeriodo.PercentualDentroDaMeta);
        Assert.Equal(1, detalhe.ResumoPeriodo.QuantidadeHipoglicemia);
        Assert.Equal(1, detalhe.ResumoPeriodo.QuantidadeHiperglicemia);

        var diaMaisRecente = detalhe.DiasAgrupados[0];
        Assert.Equal(new DateOnly(2026, 12, 8), diaMaisRecente.Data);
        Assert.Equal(3, diaMaisRecente.Afericoes.Count);
        Assert.Equal(125.0, diaMaisRecente.MediaDiariaMgDl);
        Assert.Equal(65, diaMaisRecente.MinimaDiariaMgDl);
        Assert.Equal(200, diaMaisRecente.MaximaDiariaMgDl);
    }

    [Fact]
    public async Task ObterDetalheAgrupado_ComFiltroDeMomento_DeveFiltrarAfericoes()
    {
        var paciente = new Paciente("Julia", null, TipoPerfilGlicemico.Monitoramento, 70, 140);
        var hoje = DateTimeOffset.Now;
        paciente.RegistrarAfericao(95, hoje.AddHours(-3), MomentoAfericao.Jejum);
        paciente.RegistrarAfericao(135, hoje.AddHours(-1), MomentoAfericao.PosRefeicao);

        var repo = new InMemoryPacienteRepository([paciente]);
        var useCases = new PacienteUseCases(repo);

        var result = await useCases.ObterDetalheAgrupadoAsync(paciente.Id, dias: 7, momentoFiltro: MomentoAfericaoDto.Jejum);

        Assert.True(result.IsSuccess);
        Assert.Equal(1, result.Value!.ResumoPeriodo.TotalAfericoes);
        Assert.Equal(95, result.Value.ResumoPeriodo.MediaMgDl);
    }

    private sealed class InMemoryPacienteRepository(IEnumerable<Paciente> seed) : IPacienteRepository
    {
        private readonly List<Paciente> _items = [.. seed];

        public Task<IReadOnlyList<Paciente>> ListarTodosAsync(CancellationToken cancellationToken = default)
            => Task.FromResult<IReadOnlyList<Paciente>>(_items);

        public Task<Paciente?> ObterPorIdAsync(Guid id, CancellationToken cancellationToken = default)
            => Task.FromResult(_items.FirstOrDefault(p => p.Id == id));

        public Task<Paciente?> ObterPorIdComAfericoesAsync(Guid id, DateTimeOffset? inicio = null, DateTimeOffset? fim = null, CancellationToken cancellationToken = default)
            => Task.FromResult(_items.FirstOrDefault(p => p.Id == id));

        public Task AdicionarAsync(Paciente paciente, CancellationToken cancellationToken = default)
        {
            _items.Add(paciente);
            return Task.CompletedTask;
        }

        public Task RemoverAsync(Paciente paciente, CancellationToken cancellationToken = default)
        {
            _items.Remove(paciente);
            return Task.CompletedTask;
        }

        public Task SalvarAlteracoesAsync(CancellationToken cancellationToken = default)
            => Task.CompletedTask;
    }
}
