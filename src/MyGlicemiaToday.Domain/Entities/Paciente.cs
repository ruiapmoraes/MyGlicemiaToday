using MyGlicemiaToday.Domain.Enums;
using MyGlicemiaToday.Domain.Exceptions;

namespace MyGlicemiaToday.Domain.Entities;

public sealed class Paciente
{
    private readonly List<AfericaoGlicemia> _afericoes = [];

    private Paciente() { }

    public Paciente(
        string nome,
        DateOnly? dataNascimento,
        TipoPerfilGlicemico tipoPerfil,
        int metaMinimaMgDl = 70,
        int metaMaximaMgDl = 140,
        string? observacoes = null)
    {
        Id = Guid.NewGuid();
        CriadoEm = DateTimeOffset.UtcNow;
        Atualizar(nome, dataNascimento, tipoPerfil, metaMinimaMgDl, metaMaximaMgDl, observacoes);
    }

    public Guid Id { get; private set; }
    public string Nome { get; private set; } = string.Empty;
    public DateOnly? DataNascimento { get; private set; }
    public TipoPerfilGlicemico TipoPerfil { get; private set; }
    public int MetaMinimaMgDl { get; private set; }
    public int MetaMaximaMgDl { get; private set; }
    public string? Observacoes { get; private set; }
    public DateTimeOffset CriadoEm { get; private set; }

    public IReadOnlyCollection<AfericaoGlicemia> Afericoes => _afericoes.AsReadOnly();

    public void Atualizar(
        string nome,
        DateOnly? dataNascimento,
        TipoPerfilGlicemico tipoPerfil,
        int metaMinimaMgDl,
        int metaMaximaMgDl,
        string? observacoes)
    {
        if (string.IsNullOrWhiteSpace(nome))
            throw new DomainException("O nome do paciente é obrigatório.");

        var nomeTrimmed = nome.Trim();
        if (nomeTrimmed.Length > 120)
            throw new DomainException("O nome do paciente deve ter no máximo 120 caracteres.");

        if (metaMinimaMgDl < 40 || metaMinimaMgDl > 200)
            throw new DomainException("A meta mínima deve estar entre 40 e 200 mg/dL.");

        if (metaMaximaMgDl <= metaMinimaMgDl || metaMaximaMgDl > 350)
            throw new DomainException("A meta máxima deve ser maior que a meta mínima e no máximo 350 mg/dL.");

        Nome = nomeTrimmed;
        DataNascimento = dataNascimento;
        TipoPerfil = tipoPerfil;
        MetaMinimaMgDl = metaMinimaMgDl;
        MetaMaximaMgDl = metaMaximaMgDl;
        Observacoes = string.IsNullOrWhiteSpace(observacoes) ? null : observacoes.Trim();
    }

    public AfericaoGlicemia RegistrarAfericao(
        int valorMgDl,
        DateTimeOffset dataHoraAfericao,
        MomentoAfericao momento,
        string? observacao = null)
    {
        var afericao = new AfericaoGlicemia(Id, valorMgDl, dataHoraAfericao, momento, observacao);
        _afericoes.Add(afericao);
        return afericao;
    }

    public ClassificacaoGlicemica ClassificarValor(int valorMgDl)
    {
        if (valorMgDl < MetaMinimaMgDl)
            return ClassificacaoGlicemica.Hipoglicemia;

        if (valorMgDl <= MetaMaximaMgDl)
            return ClassificacaoGlicemica.DentroDaMeta;

        var limiteAlerta = Math.Max(MetaMaximaMgDl + 40, 180);
        return valorMgDl <= limiteAlerta
            ? ClassificacaoGlicemica.AlertaElevada
            : ClassificacaoGlicemica.Hiperglicemia;
    }
}
