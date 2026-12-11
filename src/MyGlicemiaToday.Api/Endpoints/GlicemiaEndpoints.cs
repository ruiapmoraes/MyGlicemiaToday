using MyGlicemiaToday.Application.Afericoes;
using MyGlicemiaToday.Application.Common;
using MyGlicemiaToday.Application.Dashboard;
using MyGlicemiaToday.Application.Export;
using MyGlicemiaToday.Application.Localidades;
using MyGlicemiaToday.Application.Pacientes;
using MyGlicemiaToday.Application.Unidades;
using MyGlicemiaToday.Contracts.Afericoes;
using MyGlicemiaToday.Contracts.Enums;
using MyGlicemiaToday.Contracts.Pacientes;
using MyGlicemiaToday.Contracts.Unidades;

namespace MyGlicemiaToday.Api.Endpoints;

public static class GlicemiaEndpoints
{
    public static IEndpointRouteBuilder MapGlicemiaEndpoints(this IEndpointRouteBuilder app)
    {
        var api = app.MapGroup("/api");

        api.MapGet("/dashboard", async (IDashboardUseCases useCases, CancellationToken ct) =>
            Results.Ok(await useCases.ObterResumoAsync(ct)))
            .WithName("ObterDashboard");

        var localidades = api.MapGroup("/localidades");

        localidades.MapGet("/estados", async (ILocalidadesService service, CancellationToken ct) =>
            Results.Ok(await service.ListarEstadosAsync(ct)))
            .WithName("ListarEstadosBrasil");

        localidades.MapGet("/estados/{uf}/cidades", async (string uf, ILocalidadesService service, CancellationToken ct) =>
            Results.Ok(await service.ListarCidadesPorUfAsync(uf, ct)))
            .WithName("ListarCidadesPorUf");

        var unidades = api.MapGroup("/unidades");

        unidades.MapGet("/", async (IUnidadeSaudeUseCases useCases, CancellationToken ct) =>
            Results.Ok(await useCases.ListarAsync(ct)))
            .WithName("ListarUnidades");

        unidades.MapGet("/{id:guid}", async (Guid id, IUnidadeSaudeUseCases useCases, CancellationToken ct) =>
        {
            var result = await useCases.ObterPorIdAsync(id, ct);
            return result.ToHttpResult();
        }).WithName("ObterUnidadePorId");

        unidades.MapPost("/", async (
            CriarUnidadeSaudeRequest request,
            IUnidadeSaudeUseCases useCases,
            CancellationToken ct) =>
        {
            var result = await useCases.CriarAsync(request, ct);
            return result.IsSuccess
                ? Results.Created($"/api/unidades/{result.Value!.Id}", result.Value)
                : result.ToHttpError();
        }).WithName("CriarUnidade");

        unidades.MapPut("/{id:guid}", async (
            Guid id,
            AtualizarUnidadeSaudeRequest request,
            IUnidadeSaudeUseCases useCases,
            CancellationToken ct) =>
        {
            var result = await useCases.AtualizarAsync(id, request, ct);
            return result.ToHttpResult();
        }).WithName("AtualizarUnidade");

        var pacientes = api.MapGroup("/pacientes");

        pacientes.MapGet("/", async (IPacienteUseCases useCases, CancellationToken ct) =>
            Results.Ok(await useCases.ListarResumosAsync(ct)))
            .WithName("ListarPacientes");

        pacientes.MapGet("/{id:guid}", async (
            Guid id,
            int? dias,
            MomentoAfericaoDto? momento,
            IPacienteUseCases useCases,
            CancellationToken ct) =>
        {
            var result = await useCases.ObterDetalheAgrupadoAsync(id, dias, momento, ct);
            return result.ToHttpResult();
        }).WithName("ObterPacienteDetalhe");

        pacientes.MapGet("/{id:guid}/exportar/excel", async (
            Guid id,
            int? dias,
            MomentoAfericaoDto? momento,
            IPacienteUseCases useCases,
            IPacienteExportService exportService,
            bool mascararNome = false,
            CancellationToken ct = default) =>
        {
            var result = await useCases.ObterDetalheAgrupadoAsync(id, dias, momento, ct);
            if (!result.IsSuccess)
                return result.ToHttpError();

            var detalhe = AnonimizarRelatorio.AplicarMascaraSeSolicitado(result.Value!, mascararNome);
            var file = exportService.ExportarExcel(detalhe);
            return Results.File(file.Content, file.ContentType, file.FileName);
        }).WithName("ExportarPacienteExcel");

        pacientes.MapGet("/{id:guid}/exportar/pdf", async (
            Guid id,
            int? dias,
            MomentoAfericaoDto? momento,
            IPacienteUseCases useCases,
            IPacienteExportService exportService,
            bool mascararNome = false,
            CancellationToken ct = default) =>
        {
            var result = await useCases.ObterDetalheAgrupadoAsync(id, dias, momento, ct);
            if (!result.IsSuccess)
                return result.ToHttpError();

            var detalhe = AnonimizarRelatorio.AplicarMascaraSeSolicitado(result.Value!, mascararNome);
            var file = exportService.ExportarPdf(detalhe);
            return Results.File(file.Content, file.ContentType, file.FileName);
        }).WithName("ExportarPacientePdf");

        pacientes.MapGet("/{id:guid}/exportar/amgc-pdf", async (
            Guid id,
            int ano,
            int mes,
            string? unidade,
            string? prontuario,
            IPacienteUseCases useCases,
            IPacienteExportService exportService,
            bool mascararNome = false,
            CancellationToken ct = default) =>
        {
            var result = await useCases.ObterDetalheMensalAsync(id, ano, mes, ct);
            if (!result.IsSuccess)
                return result.ToHttpError();

            var detalhe = AnonimizarRelatorio.AplicarMascaraSeSolicitado(result.Value!, mascararNome);
            var unidadeEfetiva = string.IsNullOrWhiteSpace(unidade) ? detalhe.NomeUnidadeSaude : unidade;
            var prontuarioEfetivo = string.IsNullOrWhiteSpace(prontuario) ? detalhe.Prontuario : prontuario;

            var file = exportService.ExportarPdfMapaMensalAmgc(detalhe, ano, mes, unidadeEfetiva, prontuarioEfetivo);
            return Results.File(file.Content, file.ContentType, file.FileName);
        }).WithName("ExportarMapaMensalAmgcPdf");

        pacientes.MapPost("/", async (
            CriarPacienteRequest request,
            IPacienteUseCases useCases,
            CancellationToken ct) =>
        {
            var result = await useCases.CriarAsync(request, ct);
            return result.IsSuccess
                ? Results.Created($"/api/pacientes/{result.Value!.Id}", result.Value)
                : result.ToHttpError();
        }).WithName("CriarPaciente");

        pacientes.MapPut("/{id:guid}", async (
            Guid id,
            AtualizarPacienteRequest request,
            IPacienteUseCases useCases,
            CancellationToken ct) =>
        {
            var result = await useCases.AtualizarAsync(id, request, ct);
            return result.ToHttpResult();
        }).WithName("AtualizarPaciente");

        pacientes.MapDelete("/{id:guid}", async (
            Guid id,
            IPacienteUseCases useCases,
            CancellationToken ct) =>
        {
            var result = await useCases.RemoverAsync(id, ct);
            return result.IsSuccess ? Results.NoContent() : result.ToHttpError();
        }).WithName("RemoverPaciente");

        var afericoes = api.MapGroup("/afericoes");

        afericoes.MapPost("/", async (
            RegistrarAfericaoRequest request,
            IAfericaoUseCases useCases,
            CancellationToken ct) =>
        {
            var result = await useCases.RegistrarAsync(request, ct);
            return result.IsSuccess
                ? Results.Created($"/api/afericoes/{result.Value!.Id}", result.Value)
                : result.ToHttpError();
        }).WithName("RegistrarAfericao");

        afericoes.MapDelete("/{id:guid}", async (
            Guid id,
            IAfericaoUseCases useCases,
            CancellationToken ct) =>
        {
            var result = await useCases.RemoverAsync(id, ct);
            return result.IsSuccess ? Results.NoContent() : result.ToHttpError();
        }).WithName("RemoverAfericao");

        return app;
    }

    private static IResult ToHttpResult<T>(this Result<T> result) =>
        result.IsSuccess ? Results.Ok(result.Value) : result.ToHttpError();

    private static IResult ToHttpError<T>(this Result<T> result) =>
        result.Error?.Type switch
        {
            ErrorType.NotFound => Results.NotFound(new { error = result.Error.Message }),
            _ => Results.BadRequest(new { error = result.Error?.Message ?? "Erro de validação." })
        };
}
