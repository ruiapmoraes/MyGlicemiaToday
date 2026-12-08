using MyGlicemiaToday.Domain.Entities;
using MyGlicemiaToday.Domain.Enums;
using MyGlicemiaToday.Domain.Exceptions;

namespace MyGlicemiaToday.UnitTests.Domain;

public sealed class PacienteTests
{
    [Fact]
    public void CriarPaciente_ComNomeVazio_DeveLancarDomainException()
    {
        var act = () => new Paciente("   ", null, TipoPerfilGlicemico.Tipo2);

        Assert.Throws<DomainException>(act);
    }

    [Theory]
    [InlineData(39, 140)]
    [InlineData(150, 140)]
    [InlineData(70, 351)]
    public void CriarPaciente_ComMetasInvalidas_DeveLancarDomainException(int min, int max)
    {
        var act = () => new Paciente("Maria", null, TipoPerfilGlicemico.Tipo2, min, max);

        Assert.Throws<DomainException>(act);
    }

    [Theory]
    [InlineData(65, ClassificacaoGlicemica.Hipoglicemia)]
    [InlineData(70, ClassificacaoGlicemica.DentroDaMeta)]
    [InlineData(140, ClassificacaoGlicemica.DentroDaMeta)]
    [InlineData(165, ClassificacaoGlicemica.AlertaElevada)]
    [InlineData(210, ClassificacaoGlicemica.Hiperglicemia)]
    public void ClassificarValor_DeveRetornarClassificacaoEsperada(int valor, ClassificacaoGlicemica esperado)
    {
        var paciente = new Paciente("João", null, TipoPerfilGlicemico.Tipo1, 70, 140);

        var resultado = paciente.ClassificarValor(valor);

        Assert.Equal(esperado, resultado);
    }

    [Theory]
    [InlineData(19)]
    [InlineData(801)]
    public void RegistrarAfericao_ForaDaFaixaFisiologica_DeveLancarDomainException(int valorInvalido)
    {
        var paciente = new Paciente("Ana", null, TipoPerfilGlicemico.Gestacional, 65, 120);

        var act = () => paciente.RegistrarAfericao(valorInvalido, DateTimeOffset.UtcNow, MomentoAfericao.Jejum);

        Assert.Throws<DomainException>(act);
    }
}
