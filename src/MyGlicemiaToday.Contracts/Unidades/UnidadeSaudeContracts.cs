namespace MyGlicemiaToday.Contracts.Unidades;

public sealed record UnidadeSaudeDto(
    Guid Id,
    string Nome,
    string? CodigoCnes,
    string? Cidade,
    string? Uf,
    bool Ativa);

public sealed record CriarUnidadeSaudeRequest(
    string Nome,
    string? CodigoCnes = null,
    string? Cidade = null,
    string? Uf = null);

public sealed record AtualizarUnidadeSaudeRequest(
    string Nome,
    string? CodigoCnes = null,
    string? Cidade = null,
    string? Uf = null,
    bool Ativa = true);
