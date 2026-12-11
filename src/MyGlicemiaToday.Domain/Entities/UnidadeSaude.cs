using MyGlicemiaToday.Domain.Exceptions;

namespace MyGlicemiaToday.Domain.Entities;

public sealed class UnidadeSaude
{
    private UnidadeSaude() { }

    public UnidadeSaude(
        string nome,
        string? codigoCnes = null,
        string? cidade = null,
        string? uf = null,
        bool ativa = true)
    {
        Id = Guid.NewGuid();
        CriadoEm = DateTimeOffset.UtcNow;
        Atualizar(nome, codigoCnes, cidade, uf, ativa);
    }

    public Guid Id { get; private set; }
    public string Nome { get; private set; } = string.Empty;
    public string? CodigoCnes { get; private set; }
    public string? Cidade { get; private set; }
    public string? Uf { get; private set; }
    public bool Ativa { get; private set; }
    public DateTimeOffset CriadoEm { get; private set; }

    public void Atualizar(
        string nome,
        string? codigoCnes,
        string? cidade,
        string? uf,
        bool ativa)
    {
        if (string.IsNullOrWhiteSpace(nome))
            throw new DomainException("O nome da unidade de saúde é obrigatório.");

        var nomeTrimmed = nome.Trim();
        if (nomeTrimmed.Length > 120)
            throw new DomainException("O nome da unidade de saúde deve ter no máximo 120 caracteres.");

        var cnesTrimmed = string.IsNullOrWhiteSpace(codigoCnes) ? null : codigoCnes.Trim();
        if (cnesTrimmed?.Length > 20)
            throw new DomainException("O código CNES deve ter no máximo 20 caracteres.");

        var cidadeTrimmed = string.IsNullOrWhiteSpace(cidade) ? null : cidade.Trim();
        if (cidadeTrimmed?.Length > 80)
            throw new DomainException("A cidade deve ter no máximo 80 caracteres.");

        string? ufNormalizada = null;
        if (!string.IsNullOrWhiteSpace(uf))
        {
            ufNormalizada = uf.Trim().ToUpperInvariant();
            if (ufNormalizada.Length != 2)
                throw new DomainException("A UF deve conter exatamente 2 caracteres.");
        }

        Nome = nomeTrimmed;
        CodigoCnes = cnesTrimmed;
        Cidade = cidadeTrimmed;
        Uf = ufNormalizada;
        Ativa = ativa;
    }
}
