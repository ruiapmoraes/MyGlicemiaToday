using MyGlicemiaToday.Domain.Entities;

namespace MyGlicemiaToday.Domain.Repositories;

public interface IAfericaoGlicemiaRepository
{
    Task AdicionarAsync(AfericaoGlicemia afericao, CancellationToken cancellationToken = default);
    Task<AfericaoGlicemia?> ObterPorIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task RemoverAsync(AfericaoGlicemia afericao, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<AfericaoGlicemia>> ListarPorPeriodoAsync(DateTimeOffset inicio, DateTimeOffset fim, CancellationToken cancellationToken = default);
    Task SalvarAlteracoesAsync(CancellationToken cancellationToken = default);
}
