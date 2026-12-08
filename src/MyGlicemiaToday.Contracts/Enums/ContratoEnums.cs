namespace MyGlicemiaToday.Contracts.Enums;

public enum TipoPerfilDto
{
    Tipo1 = 1,
    Tipo2 = 2,
    Gestacional = 3,
    PreDiabetes = 4,
    Monitoramento = 5
}

public enum MomentoAfericaoDto
{
    Jejum = 1,
    PreRefeicao = 2,
    PosRefeicao = 3,
    AntesDormir = 4,
    Madrugada = 5,
    Outro = 6
}

public enum ClassificacaoGlicemicaDto
{
    Hipoglicemia = 1,
    DentroDaMeta = 2,
    AlertaElevada = 3,
    Hiperglicemia = 4
}
