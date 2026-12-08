using MyGlicemiaToday.Domain.Entities;

namespace MyGlicemiaToday.Domain.Repositories;

public interface IPacienteRepository
{
    Task<IReadOnlyList<Paciente>> ListarTodosAsync(CancellationToken cancellationToken = default);
    Task<Paciente?> ObterPorIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Paciente?> ObterPorIdComAfericoesAsync(Guid id, DateTimeOffset? inicio = null, DateTimeOffset? fim = null, CancellationToken cancellationToken = default);
    Task AdicionarAsync(Paciente paciente, CancellationToken cancellationToken = default);
    Task RemoverAsync(Paciente paciente, CancellationToken cancellationToken = default);
    Task SalvarAlteracoesAsync(CancellationToken cancellationToken = default);
}
