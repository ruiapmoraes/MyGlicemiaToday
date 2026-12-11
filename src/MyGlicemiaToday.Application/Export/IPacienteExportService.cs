using MyGlicemiaToday.Contracts.Pacientes;

namespace MyGlicemiaToday.Application.Export;

public sealed record ExportedFile(byte[] Content, string ContentType, string FileName);

public interface IPacienteExportService
{
    ExportedFile ExportarExcel(PacienteDetalheAgrupadoDto detalhe);
    ExportedFile ExportarPdf(PacienteDetalheAgrupadoDto detalhe);
    ExportedFile ExportarPdfMapaMensalAmgc(
        PacienteDetalheAgrupadoDto detalhe,
        int ano,
        int mes,
        string? unidade = null,
        string? prontuario = null);
}
