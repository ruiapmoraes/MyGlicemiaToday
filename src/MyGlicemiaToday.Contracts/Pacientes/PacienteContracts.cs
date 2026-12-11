using MyGlicemiaToday.Contracts.Afericoes;
using MyGlicemiaToday.Contracts.Enums;

namespace MyGlicemiaToday.Contracts.Pacientes;

public sealed record CriarPacienteRequest(
    string Nome,
    DateOnly? DataNascimento,
    TipoPerfilDto TipoPerfil,
    int MetaMinimaMgDl = 70,
    int MetaMaximaMgDl = 140,
    string? Prontuario = null,
    string? Observacoes = null);

public sealed record AtualizarPacienteRequest(
    string Nome,
    DateOnly? DataNascimento,
    TipoPerfilDto TipoPerfil,
    int MetaMinimaMgDl,
    int MetaMaximaMgDl,
    string? Prontuario = null,
    string? Observacoes = null);

public sealed record PacienteResumoDto(
    Guid Id,
    Guid UnidadeSaudeId,
    string? NomeUnidadeSaude,
    string Nome,
    string? Prontuario,
    DateOnly? DataNascimento,
    TipoPerfilDto TipoPerfil,
    int MetaMinimaMgDl,
    int MetaMaximaMgDl,
    int TotalAfericoes,
    int? UltimaAfericaoValor,
    DateTimeOffset? UltimaAfericaoDataHora,
    ClassificacaoGlicemicaDto? UltimaClassificacao,
    double? MediaUltimos7Dias);

public sealed record ResumoPeriodoDto(
    int TotalAfericoes,
    double? MediaMgDl,
    int? MinimaMgDl,
    int? MaximaMgDl,
    double PercentualDentroDaMeta,
    int QuantidadeHipoglicemia,
    int QuantidadeHiperglicemia);

public sealed record AfericoesPorDiaDto(
    DateOnly Data,
    double MediaDiariaMgDl,
    int MinimaDiariaMgDl,
    int MaximaDiariaMgDl,
    IReadOnlyList<AfericaoDto> Afericoes);

public sealed record PacienteDetalheAgrupadoDto(
    Guid Id,
    Guid UnidadeSaudeId,
    string? NomeUnidadeSaude,
    string Nome,
    string? Prontuario,
    DateOnly? DataNascimento,
    TipoPerfilDto TipoPerfil,
    int MetaMinimaMgDl,
    int MetaMaximaMgDl,
    string? Observacoes,
    ResumoPeriodoDto ResumoPeriodo,
    IReadOnlyList<AfericoesPorDiaDto> DiasAgrupados);
