using MyGlicemiaToday.Application.Common;
using MyGlicemiaToday.Application.Mappers;
using MyGlicemiaToday.Contracts.Enums;
using MyGlicemiaToday.Contracts.Pacientes;
using MyGlicemiaToday.Domain.Entities;
using MyGlicemiaToday.Domain.Enums;
using MyGlicemiaToday.Domain.Exceptions;
using MyGlicemiaToday.Domain.Repositories;

namespace MyGlicemiaToday.Application.Pacientes;

public interface IPacienteUseCases
{
    Task<IReadOnlyList<PacienteResumoDto>> ListarResumosAsync(CancellationToken cancellationToken = default);
    Task<Result<PacienteDetalheAgrupadoDto>> ObterDetalheAgrupadoAsync(
        Guid pacienteId,
        int? dias = 30,
        MomentoAfericaoDto? momentoFiltro = null,
        CancellationToken cancellationToken = default);
    Task<Result<PacienteDetalheAgrupadoDto>> ObterDetalheMensalAsync(
        Guid pacienteId,
        int ano,
        int mes,
        CancellationToken cancellationToken = default);
    Task<Result<PacienteResumoDto>> CriarAsync(CriarPacienteRequest request, CancellationToken cancellationToken = default);
    Task<Result<PacienteResumoDto>> AtualizarAsync(Guid id, AtualizarPacienteRequest request, CancellationToken cancellationToken = default);
    Task<Result<bool>> RemoverAsync(Guid id, CancellationToken cancellationToken = default);
}

public sealed class PacienteUseCases(
    IPacienteRepository pacienteRepository,
    IUnidadeSaudeRepository unidadeSaudeRepository,
    ITenantContext tenantContext) : IPacienteUseCases
{
    public async Task<IReadOnlyList<PacienteResumoDto>> ListarResumosAsync(CancellationToken cancellationToken = default)
    {
        var pacientes = await pacienteRepository.ListarTodosAsync(cancellationToken);
        var limite7Dias = DateTimeOffset.UtcNow.AddDays(-7);

        return pacientes
            .Select(p => CriarResumo(p, limite7Dias))
            .OrderBy(p => p.Nome)
            .ToList();
    }

    public async Task<Result<PacienteDetalheAgrupadoDto>> ObterDetalheAgrupadoAsync(
        Guid pacienteId,
        int? dias = 30,
        MomentoAfericaoDto? momentoFiltro = null,
        CancellationToken cancellationToken = default)
    {
        DateTimeOffset? inicio = dias is > 0
            ? DateTimeOffset.UtcNow.Date.AddDays(-(dias.Value - 1))
            : null;

        var paciente = await pacienteRepository.ObterPorIdComAfericoesAsync(
            pacienteId,
            inicio,
            fim: null,
            cancellationToken);

        if (paciente is null)
            return Result<PacienteDetalheAgrupadoDto>.Failure("Paciente não encontrado.", ErrorType.NotFound);

        var afericoesFiltradas = paciente.Afericoes.AsEnumerable();
        if (momentoFiltro.HasValue)
        {
            var momentoDomain = momentoFiltro.Value.ToDomain();
            afericoesFiltradas = afericoesFiltradas.Where(a => a.Momento == momentoDomain);
        }

        var listaAfericoes = afericoesFiltradas
            .OrderByDescending(a => a.DataHoraAfericao)
            .ToList();

        var detalhe = MontarDetalhe(paciente, listaAfericoes);
        return Result<PacienteDetalheAgrupadoDto>.Success(detalhe);
    }

    public async Task<Result<PacienteDetalheAgrupadoDto>> ObterDetalheMensalAsync(
        Guid pacienteId,
        int ano,
        int mes,
        CancellationToken cancellationToken = default)
    {
        if (mes < 1 || mes > 12 || ano < 2000 || ano > 2100)
            return Result<PacienteDetalheAgrupadoDto>.Failure("Mês ou ano inválido.", ErrorType.Validation);

        var offset = TimeZoneInfo.Local.GetUtcOffset(new DateTime(ano, mes, 1));
        var inicio = new DateTimeOffset(ano, mes, 1, 0, 0, 0, offset).AddDays(-1);
        var fim = new DateTimeOffset(ano, mes, 1, 0, 0, 0, offset).AddMonths(1).AddDays(1);

        var paciente = await pacienteRepository.ObterPorIdComAfericoesAsync(
            pacienteId,
            inicio,
            fim,
            cancellationToken);

        if (paciente is null)
            return Result<PacienteDetalheAgrupadoDto>.Failure("Paciente não encontrado.", ErrorType.NotFound);

        var listaAfericoes = paciente.Afericoes
            .Where(a =>
            {
                var local = a.DataHoraAfericao.ToLocalTime();
                return local.Year == ano && local.Month == mes;
            })
            .OrderBy(a => a.DataHoraAfericao)
            .ToList();

        return Result<PacienteDetalheAgrupadoDto>.Success(MontarDetalhe(paciente, listaAfericoes));
    }

    private static PacienteDetalheAgrupadoDto MontarDetalhe(Paciente paciente, IReadOnlyList<AfericaoGlicemia> listaAfericoes)
    {
        var resumoPeriodo = CalcularResumoPeriodo(paciente, listaAfericoes);

        var diasAgrupados = listaAfericoes
            .GroupBy(a => DateOnly.FromDateTime(a.DataHoraAfericao.LocalDateTime))
            .OrderByDescending(g => g.Key)
            .Select(g =>
            {
                var afericoesDoDia = g
                    .OrderBy(a => a.DataHoraAfericao)
                    .Select(a => a.ToDto(paciente))
                    .ToList();

                return new AfericoesPorDiaDto(
                    g.Key,
                    Math.Round(g.Average(a => a.ValorMgDl), 1),
                    g.Min(a => a.ValorMgDl),
                    g.Max(a => a.ValorMgDl),
                    afericoesDoDia);
            })
            .ToList();

        return new PacienteDetalheAgrupadoDto(
            paciente.Id,
            paciente.UnidadeSaudeId,
            paciente.UnidadeSaude?.Nome,
            paciente.Nome,
            paciente.Prontuario,
            paciente.DataNascimento,
            paciente.TipoPerfil.ToDto(),
            paciente.MetaMinimaMgDl,
            paciente.MetaMaximaMgDl,
            paciente.Observacoes,
            resumoPeriodo,
            diasAgrupados);
    }

    public async Task<Result<PacienteResumoDto>> CriarAsync(CriarPacienteRequest request, CancellationToken cancellationToken = default)
    {
        if (!tenantContext.UnidadeSaudeId.HasValue)
            return Result<PacienteResumoDto>.Failure("Selecione uma unidade de saúde (X-Tenant-Id) para cadastrar o paciente.", ErrorType.Validation);

        var unidade = await unidadeSaudeRepository.ObterPorIdAsync(tenantContext.UnidadeSaudeId.Value, cancellationToken);
        if (unidade is null)
            return Result<PacienteResumoDto>.Failure("Unidade de saúde informada não foi encontrada.", ErrorType.NotFound);

        try
        {
            var paciente = new Paciente(
                unidade.Id,
                request.Nome,
                request.DataNascimento,
                request.TipoPerfil.ToDomain(),
                request.MetaMinimaMgDl,
                request.MetaMaximaMgDl,
                request.Prontuario,
                request.Observacoes);

            await pacienteRepository.AdicionarAsync(paciente, cancellationToken);
            await pacienteRepository.SalvarAlteracoesAsync(cancellationToken);

            var resumo = CriarResumo(paciente, DateTimeOffset.UtcNow.AddDays(-7)) with
            {
                NomeUnidadeSaude = unidade.Nome
            };
            return Result<PacienteResumoDto>.Success(resumo);
        }
        catch (DomainException ex)
        {
            return Result<PacienteResumoDto>.Failure(ex.Message, ErrorType.Validation);
        }
    }

    public async Task<Result<PacienteResumoDto>> AtualizarAsync(
        Guid id,
        AtualizarPacienteRequest request,
        CancellationToken cancellationToken = default)
    {
        var paciente = await pacienteRepository.ObterPorIdComAfericoesAsync(id, cancellationToken: cancellationToken);
        if (paciente is null)
            return Result<PacienteResumoDto>.Failure("Paciente não encontrado.", ErrorType.NotFound);

        try
        {
            paciente.Atualizar(
                request.Nome,
                request.DataNascimento,
                request.TipoPerfil.ToDomain(),
                request.MetaMinimaMgDl,
                request.MetaMaximaMgDl,
                request.Prontuario,
                request.Observacoes);

            await pacienteRepository.SalvarAlteracoesAsync(cancellationToken);
            return Result<PacienteResumoDto>.Success(CriarResumo(paciente, DateTimeOffset.UtcNow.AddDays(-7)));
        }
        catch (DomainException ex)
        {
            return Result<PacienteResumoDto>.Failure(ex.Message, ErrorType.Validation);
        }
    }

    public async Task<Result<bool>> RemoverAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var paciente = await pacienteRepository.ObterPorIdAsync(id, cancellationToken);
        if (paciente is null)
            return Result<bool>.Failure("Paciente não encontrado.", ErrorType.NotFound);

        await pacienteRepository.RemoverAsync(paciente, cancellationToken);
        await pacienteRepository.SalvarAlteracoesAsync(cancellationToken);
        return Result<bool>.Success(true);
    }

    internal static PacienteResumoDto CriarResumo(Paciente paciente, DateTimeOffset limite7Dias)
    {
        var ultima = paciente.Afericoes
            .OrderByDescending(a => a.DataHoraAfericao)
            .FirstOrDefault();

        var ultimos7Dias = paciente.Afericoes
            .Where(a => a.DataHoraAfericao >= limite7Dias)
            .ToList();

        double? media7Dias = ultimos7Dias.Count > 0
            ? Math.Round(ultimos7Dias.Average(a => a.ValorMgDl), 1)
            : null;

        return new PacienteResumoDto(
            paciente.Id,
            paciente.UnidadeSaudeId,
            paciente.UnidadeSaude?.Nome,
            paciente.Nome,
            paciente.Prontuario,
            paciente.DataNascimento,
            paciente.TipoPerfil.ToDto(),
            paciente.MetaMinimaMgDl,
            paciente.MetaMaximaMgDl,
            paciente.Afericoes.Count,
            ultima?.ValorMgDl,
            ultima?.DataHoraAfericao,
            ultima is not null ? paciente.ClassificarValor(ultima.ValorMgDl).ToDto() : null,
            media7Dias);
    }

    private static ResumoPeriodoDto CalcularResumoPeriodo(Paciente paciente, IReadOnlyList<AfericaoGlicemia> afericoes)
    {
        if (afericoes.Count == 0)
            return new ResumoPeriodoDto(0, null, null, null, 0, 0, 0);

        var dentroDaMeta = 0;
        var hipoglicemia = 0;
        var hiperglicemia = 0;

        foreach (var afericao in afericoes)
        {
            var classificacao = paciente.ClassificarValor(afericao.ValorMgDl);
            switch (classificacao)
            {
                case ClassificacaoGlicemica.DentroDaMeta:
                    dentroDaMeta++;
                    break;
                case ClassificacaoGlicemica.Hipoglicemia:
                    hipoglicemia++;
                    break;
                case ClassificacaoGlicemica.Hiperglicemia:
                    hiperglicemia++;
                    break;
            }
        }

        var percentualNaMeta = Math.Round((double)dentroDaMeta / afericoes.Count * 100.0, 1);

        return new ResumoPeriodoDto(
            afericoes.Count,
            Math.Round(afericoes.Average(a => a.ValorMgDl), 1),
            afericoes.Min(a => a.ValorMgDl),
            afericoes.Max(a => a.ValorMgDl),
            percentualNaMeta,
            hipoglicemia,
            hiperglicemia);
    }
}
