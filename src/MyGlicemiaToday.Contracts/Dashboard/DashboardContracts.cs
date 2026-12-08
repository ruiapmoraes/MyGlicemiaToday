using MyGlicemiaToday.Contracts.Enums;
using MyGlicemiaToday.Contracts.Pacientes;

namespace MyGlicemiaToday.Contracts.Dashboard;

public sealed record AfericaoRecenteComPacienteDto(
    Guid Id,
    Guid PacienteId,
    string NomePaciente,
    int ValorMgDl,
    DateTimeOffset DataHoraAfericao,
    MomentoAfericaoDto Momento,
    ClassificacaoGlicemicaDto Classificacao,
    string? Observacao);

public sealed record DashboardResumoDto(
    int TotalPacientes,
    int TotalAfericoesHoje,
    int AlertasRecentes24h,
    IReadOnlyList<PacienteResumoDto> Pacientes,
    IReadOnlyList<AfericaoRecenteComPacienteDto> UltimasAfericoes);
