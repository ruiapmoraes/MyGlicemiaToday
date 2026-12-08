using MyGlicemiaToday.Contracts.Enums;

namespace MyGlicemiaToday.Contracts.Afericoes;

public sealed record RegistrarAfericaoRequest(
    Guid PacienteId,
    int ValorMgDl,
    DateTimeOffset DataHoraAfericao,
    MomentoAfericaoDto Momento,
    string? Observacao = null);

public sealed record AfericaoDto(
    Guid Id,
    Guid PacienteId,
    int ValorMgDl,
    DateTimeOffset DataHoraAfericao,
    MomentoAfericaoDto Momento,
    ClassificacaoGlicemicaDto Classificacao,
    string? Observacao);
