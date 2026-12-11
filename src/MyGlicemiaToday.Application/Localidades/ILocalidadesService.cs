using MyGlicemiaToday.Contracts.Localidades;

namespace MyGlicemiaToday.Application.Localidades;

public interface ILocalidadesService
{
    Task<IReadOnlyList<EstadoDto>> ListarEstadosAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<CidadeDto>> ListarCidadesPorUfAsync(string uf, CancellationToken cancellationToken = default);
}
