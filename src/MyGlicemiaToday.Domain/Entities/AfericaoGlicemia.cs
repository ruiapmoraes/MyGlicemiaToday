using MyGlicemiaToday.Domain.Enums;
using MyGlicemiaToday.Domain.Exceptions;

namespace MyGlicemiaToday.Domain.Entities;

public sealed class AfericaoGlicemia
{
    public const int ValorMinimoFisiologico = 20;
    public const int ValorMaximoFisiologico = 800;

    private AfericaoGlicemia() { }

    public AfericaoGlicemia(
        Guid pacienteId,
        int valorMgDl,
        DateTimeOffset dataHoraAfericao,
        MomentoAfericao momento,
        string? observacao = null)
    {
        if (pacienteId == Guid.Empty)
            throw new DomainException("O paciente da aferição é obrigatório.");

        if (valorMgDl < ValorMinimoFisiologico || valorMgDl > ValorMaximoFisiologico)
            throw new DomainException(
                $"O valor da glicemia deve estar entre {ValorMinimoFisiologico} e {ValorMaximoFisiologico} mg/dL.");

        Id = Guid.NewGuid();
        PacienteId = pacienteId;
        ValorMgDl = valorMgDl;
        DataHoraAfericao = dataHoraAfericao;
        Momento = momento;
        Observacao = string.IsNullOrWhiteSpace(observacao) ? null : observacao.Trim();
        RegistradoEm = DateTimeOffset.UtcNow;
    }

    public Guid Id { get; private set; }
    public Guid PacienteId { get; private set; }
    public int ValorMgDl { get; private set; }
    public DateTimeOffset DataHoraAfericao { get; private set; }
    public MomentoAfericao Momento { get; private set; }
    public string? Observacao { get; private set; }
    public DateTimeOffset RegistradoEm { get; private set; }
}
