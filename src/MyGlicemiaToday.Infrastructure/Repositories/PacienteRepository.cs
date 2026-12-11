using Microsoft.EntityFrameworkCore;
using MyGlicemiaToday.Domain.Entities;
using MyGlicemiaToday.Domain.Repositories;
using MyGlicemiaToday.Infrastructure.Persistence;

namespace MyGlicemiaToday.Infrastructure.Repositories;

public sealed class PacienteRepository(AppDbContext dbContext) : IPacienteRepository
{
    public async Task<IReadOnlyList<Paciente>> ListarTodosAsync(CancellationToken cancellationToken = default)
    {
        return await dbContext.Pacientes
            .Include(p => p.UnidadeSaude)
            .Include(p => p.Afericoes)
            .AsNoTracking()
            .ToListAsync(cancellationToken);
    }

    public async Task<Paciente?> ObterPorIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await dbContext.Pacientes
            .Include(p => p.UnidadeSaude)
            .FirstOrDefaultAsync(p => p.Id == id, cancellationToken);
    }

    public async Task<Paciente?> ObterPorIdComAfericoesAsync(
        Guid id,
        DateTimeOffset? inicio = null,
        DateTimeOffset? fim = null,
        CancellationToken cancellationToken = default)
    {
        var query = dbContext.Pacientes
            .Include(p => p.UnidadeSaude)
            .AsQueryable();

        if (inicio.HasValue && fim.HasValue)
        {
            query = query.Include(p => p.Afericoes
                .Where(a => a.DataHoraAfericao >= inicio.Value && a.DataHoraAfericao <= fim.Value));
        }
        else if (inicio.HasValue)
        {
            query = query.Include(p => p.Afericoes
                .Where(a => a.DataHoraAfericao >= inicio.Value));
        }
        else if (fim.HasValue)
        {
            query = query.Include(p => p.Afericoes
                .Where(a => a.DataHoraAfericao <= fim.Value));
        }
        else
        {
            query = query.Include(p => p.Afericoes);
        }

        return await query.FirstOrDefaultAsync(p => p.Id == id, cancellationToken);
    }

    public async Task AdicionarAsync(Paciente paciente, CancellationToken cancellationToken = default)
    {
        await dbContext.Pacientes.AddAsync(paciente, cancellationToken);
    }

    public Task RemoverAsync(Paciente paciente, CancellationToken cancellationToken = default)
    {
        dbContext.Pacientes.Remove(paciente);
        return Task.CompletedTask;
    }

    public Task SalvarAlteracoesAsync(CancellationToken cancellationToken = default)
    {
        return dbContext.SaveChangesAsync(cancellationToken);
    }
}
