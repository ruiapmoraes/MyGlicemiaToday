using MyGlicemiaToday.Domain.Entities;

namespace MyGlicemiaToday.Domain.Repositories;

public interface IUnidadeSaudeRepository
{
    Task<IReadOnlyList<UnidadeSaude>> ListarTodasAsync(CancellationToken cancellationToken = default);
    Task<UnidadeSaude?> ObterPorIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task AdicionarAsync(UnidadeSaude unidade, CancellationToken cancellationToken = default);
    Task SalvarAlteracoesAsync(CancellationToken cancellationToken = default);
}
