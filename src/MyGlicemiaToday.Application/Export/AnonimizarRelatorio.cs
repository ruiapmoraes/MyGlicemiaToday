using MyGlicemiaToday.Contracts.Pacientes;

namespace MyGlicemiaToday.Application.Export;

public static class AnonimizarRelatorio
{
    public static PacienteDetalheAgrupadoDto AplicarMascaraSeSolicitado(
        PacienteDetalheAgrupadoDto detalhe,
        bool mascararNome)
    {
        if (!mascararNome)
            return detalhe;

        return detalhe with { Nome = MascararNome(detalhe.Nome) };
    }

    public static string MascararNome(string nome)
    {
        if (string.IsNullOrWhiteSpace(nome))
            return "***";

        var partes = nome.Trim().Split(' ', StringSplitOptions.RemoveEmptyEntries);
        var mascaradas = partes.Select(p =>
            p.Length <= 1
                ? "*"
                : string.Concat(p[0], new string('*', p.Length - 1)));

        return string.Join(' ', mascaradas);
    }
}
