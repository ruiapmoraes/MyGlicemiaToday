using Microsoft.EntityFrameworkCore;
using MyGlicemiaToday.Domain.Entities;
using MyGlicemiaToday.Domain.Repositories;
using MyGlicemiaToday.Infrastructure.Persistence;

namespace MyGlicemiaToday.Infrastructure.Repositories;

public sealed class AfericaoGlicemiaRepository(AppDbContext dbContext) : IAfericaoGlicemiaRepository
{
    public async Task AdicionarAsync(AfericaoGlicemia afericao, CancellationToken cancellationToken = default)
    {
        await dbContext.AfericoesGlicemia.AddAsync(afericao, cancellationToken);
    }

    public async Task<AfericaoGlicemia?> ObterPorIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await dbContext.AfericoesGlicemia
            .FirstOrDefaultAsync(a => a.Id == id, cancellationToken);
    }

    public Task RemoverAsync(AfericaoGlicemia afericao, CancellationToken cancellationToken = default)
    {
        dbContext.AfericoesGlicemia.Remove(afericao);
        return Task.CompletedTask;
    }

    public async Task<IReadOnlyList<AfericaoGlicemia>> ListarPorPeriodoAsync(
        DateTimeOffset inicio,
        DateTimeOffset fim,
        CancellationToken cancellationToken = default)
    {
        return await dbContext.AfericoesGlicemia
            .Where(a => a.DataHoraAfericao >= inicio && a.DataHoraAfericao <= fim)
            .OrderByDescending(a => a.DataHoraAfericao)
            .AsNoTracking()
            .ToListAsync(cancellationToken);
    }

    public Task SalvarAlteracoesAsync(CancellationToken cancellationToken = default)
    {
        return dbContext.SaveChangesAsync(cancellationToken);
    }
}
