using MyGlicemiaToday.Application.Common;
using MyGlicemiaToday.Contracts.Unidades;
using MyGlicemiaToday.Domain.Entities;
using MyGlicemiaToday.Domain.Exceptions;
using MyGlicemiaToday.Domain.Repositories;

namespace MyGlicemiaToday.Application.Unidades;

public interface IUnidadeSaudeUseCases
{
    Task<IReadOnlyList<UnidadeSaudeDto>> ListarAsync(CancellationToken cancellationToken = default);
    Task<Result<UnidadeSaudeDto>> ObterPorIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result<UnidadeSaudeDto>> CriarAsync(CriarUnidadeSaudeRequest request, CancellationToken cancellationToken = default);
    Task<Result<UnidadeSaudeDto>> AtualizarAsync(Guid id, AtualizarUnidadeSaudeRequest request, CancellationToken cancellationToken = default);
}

public sealed class UnidadeSaudeUseCases(IUnidadeSaudeRepository repository) : IUnidadeSaudeUseCases
{
    public async Task<IReadOnlyList<UnidadeSaudeDto>> ListarAsync(CancellationToken cancellationToken = default)
    {
        var unidades = await repository.ListarTodasAsync(cancellationToken);
        return unidades
            .OrderBy(u => u.Nome)
            .Select(ToDto)
            .ToList();
    }

    public async Task<Result<UnidadeSaudeDto>> ObterPorIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var unidade = await repository.ObterPorIdAsync(id, cancellationToken);
        return unidade is null
            ? Result<UnidadeSaudeDto>.Failure("Unidade de saúde não encontrada.", ErrorType.NotFound)
            : Result<UnidadeSaudeDto>.Success(ToDto(unidade));
    }

    public async Task<Result<UnidadeSaudeDto>> CriarAsync(CriarUnidadeSaudeRequest request, CancellationToken cancellationToken = default)
    {
        try
        {
            var unidade = new UnidadeSaude(
                request.Nome,
                request.CodigoCnes,
                request.Cidade,
                request.Uf);

            await repository.AdicionarAsync(unidade, cancellationToken);
            await repository.SalvarAlteracoesAsync(cancellationToken);
            return Result<UnidadeSaudeDto>.Success(ToDto(unidade));
        }
        catch (DomainException ex)
        {
            return Result<UnidadeSaudeDto>.Failure(ex.Message, ErrorType.Validation);
        }
    }

    public async Task<Result<UnidadeSaudeDto>> AtualizarAsync(
        Guid id,
        AtualizarUnidadeSaudeRequest request,
        CancellationToken cancellationToken = default)
    {
        var unidade = await repository.ObterPorIdAsync(id, cancellationToken);
        if (unidade is null)
            return Result<UnidadeSaudeDto>.Failure("Unidade de saúde não encontrada.", ErrorType.NotFound);

        try
        {
            unidade.Atualizar(
                request.Nome,
                request.CodigoCnes,
                request.Cidade,
                request.Uf,
                request.Ativa);

            await repository.SalvarAlteracoesAsync(cancellationToken);
            return Result<UnidadeSaudeDto>.Success(ToDto(unidade));
        }
        catch (DomainException ex)
        {
            return Result<UnidadeSaudeDto>.Failure(ex.Message, ErrorType.Validation);
        }
    }

    private static UnidadeSaudeDto ToDto(UnidadeSaude unidade) =>
        new(unidade.Id, unidade.Nome, unidade.CodigoCnes, unidade.Cidade, unidade.Uf, unidade.Ativa);
}
