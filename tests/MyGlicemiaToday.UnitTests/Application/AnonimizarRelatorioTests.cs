using MyGlicemiaToday.Application.Export;

namespace MyGlicemiaToday.UnitTests.Application;

public sealed class AnonimizarRelatorioTests
{
    [Theory]
    [InlineData("Maria Clara Oliveira", "M**** C**** O*******")]
    [InlineData("Ana", "A**")]
    [InlineData("Rui A Moraes", "R** * M*****")]
    [InlineData("   ", "***")]
    public void MascararNome_DevePreservarPrimeiraLetraEMascararRestante(string entrada, string esperado)
    {
        var resultado = AnonimizarRelatorio.MascararNome(entrada);

        Assert.Equal(esperado, resultado);
    }
}
