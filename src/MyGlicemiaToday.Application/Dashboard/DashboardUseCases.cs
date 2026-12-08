using MyGlicemiaToday.Application.Mappers;
using MyGlicemiaToday.Application.Pacientes;
using MyGlicemiaToday.Contracts.Dashboard;
using MyGlicemiaToday.Domain.Enums;
using MyGlicemiaToday.Domain.Repositories;

namespace MyGlicemiaToday.Application.Dashboard;

public interface IDashboardUseCases
{
    Task<DashboardResumoDto> ObterResumoAsync(CancellationToken cancellationToken = default);
}

public sealed class DashboardUseCases(IPacienteRepository pacienteRepository) : IDashboardUseCases
{
    public async Task<DashboardResumoDto> ObterResumoAsync(CancellationToken cancellationToken = default)
    {
        var pacientes = await pacienteRepository.ListarTodosAsync(cancellationToken);
        var agora = DateTimeOffset.UtcNow;
        var hojeLocal = DateOnly.FromDateTime(DateTime.Now);
        var limite24h = agora.AddHours(-24);
        var limite7Dias = agora.AddDays(-7);

        var resumosPacientes = pacientes
            .Select(p => PacienteUseCases.CriarResumo(p, limite7Dias))
            .OrderBy(p => p.Nome)
            .ToList();

        var todasAfericoes = pacientes
            .SelectMany(p => p.Afericoes.Select(a => (Paciente: p, Afericao: a)))
            .ToList();

        var totalHoje = todasAfericoes.Count(x =>
            DateOnly.FromDateTime(x.Afericao.DataHoraAfericao.LocalDateTime) == hojeLocal);

        var alertas24h = todasAfericoes.Count(x =>
            x.Afericao.DataHoraAfericao >= limite24h &&
            x.Paciente.ClassificarValor(x.Afericao.ValorMgDl) is
                ClassificacaoGlicemica.Hipoglicemia or ClassificacaoGlicemica.Hiperglicemia);

        var ultimasAfericoes = todasAfericoes
            .OrderByDescending(x => x.Afericao.DataHoraAfericao)
            .Take(10)
            .Select(x => new AfericaoRecenteComPacienteDto(
                x.Afericao.Id,
                x.Paciente.Id,
                x.Paciente.Nome,
                x.Afericao.ValorMgDl,
                x.Afericao.DataHoraAfericao,
                x.Afericao.Momento.ToDto(),
                x.Paciente.ClassificarValor(x.Afericao.ValorMgDl).ToDto(),
                x.Afericao.Observacao))
            .ToList();

        return new DashboardResumoDto(
            pacientes.Count,
            totalHoje,
            alertas24h,
            resumosPacientes,
            ultimasAfericoes);
    }
}
