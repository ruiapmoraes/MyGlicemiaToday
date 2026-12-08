using MyGlicemiaToday.Application.Afericoes;
using MyGlicemiaToday.Application.Common;
using MyGlicemiaToday.Application.Dashboard;
using MyGlicemiaToday.Application.Pacientes;
using MyGlicemiaToday.Contracts.Afericoes;
using MyGlicemiaToday.Contracts.Enums;
using MyGlicemiaToday.Contracts.Pacientes;

namespace MyGlicemiaToday.Api.Endpoints;

public static class GlicemiaEndpoints
{
    public static IEndpointRouteBuilder MapGlicemiaEndpoints(this IEndpointRouteBuilder app)
    {
        var api = app.MapGroup("/api");

        api.MapGet("/dashboard", async (IDashboardUseCases useCases, CancellationToken ct) =>
            Results.Ok(await useCases.ObterResumoAsync(ct)))
            .WithName("ObterDashboard");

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
