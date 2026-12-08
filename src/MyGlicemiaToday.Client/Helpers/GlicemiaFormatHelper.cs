using MyGlicemiaToday.Contracts.Enums;

namespace MyGlicemiaToday.Client.Helpers;

public static class GlicemiaFormatHelper
{
    public static string NomePerfil(TipoPerfilDto perfil) => perfil switch
    {
        TipoPerfilDto.Tipo1 => "Diabetes Tipo 1",
        TipoPerfilDto.Tipo2 => "Diabetes Tipo 2",
        TipoPerfilDto.Gestacional => "Gestacional",
        TipoPerfilDto.PreDiabetes => "Pré-diabetes",
        TipoPerfilDto.Monitoramento => "Monitoramento",
        _ => perfil.ToString()
    };

    public static string NomeMomento(MomentoAfericaoDto momento) => momento switch
    {
        MomentoAfericaoDto.Jejum => "Jejum",
        MomentoAfericaoDto.PreRefeicao => "Pré-refeição",
        MomentoAfericaoDto.PosRefeicao => "Pós-refeição",
        MomentoAfericaoDto.AntesDormir => "Antes de dormir",
        MomentoAfericaoDto.Madrugada => "Madrugada",
        MomentoAfericaoDto.Outro => "Outro",
        _ => momento.ToString()
    };

    public static string NomeClassificacao(ClassificacaoGlicemicaDto classificacao) => classificacao switch
    {
        ClassificacaoGlicemicaDto.Hipoglicemia => "Hipoglicemia",
        ClassificacaoGlicemicaDto.DentroDaMeta => "Dentro da meta",
        ClassificacaoGlicemicaDto.AlertaElevada => "Alerta elevada",
        ClassificacaoGlicemicaDto.Hiperglicemia => "Hiperglicemia",
        _ => classificacao.ToString()
    };

    public static string BadgeClassificacao(ClassificacaoGlicemicaDto classificacao) => classificacao switch
    {
        ClassificacaoGlicemicaDto.Hipoglicemia => "bg-primary",
        ClassificacaoGlicemicaDto.DentroDaMeta => "bg-success",
        ClassificacaoGlicemicaDto.AlertaElevada => "bg-warning text-dark",
        ClassificacaoGlicemicaDto.Hiperglicemia => "bg-danger",
        _ => "bg-secondary"
    };
}
