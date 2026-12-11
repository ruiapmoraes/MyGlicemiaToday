using Microsoft.EntityFrameworkCore;
using MyGlicemiaToday.Domain.Entities;
using MyGlicemiaToday.Domain.Repositories;
using MyGlicemiaToday.Infrastructure.Persistence;

namespace MyGlicemiaToday.Infrastructure.Repositories;

public sealed class UnidadeSaudeRepository(AppDbContext dbContext) : IUnidadeSaudeRepository
{
    public async Task<IReadOnlyList<UnidadeSaude>> ListarTodasAsync(CancellationToken cancellationToken = default)
    {
        return await dbContext.UnidadesSaude
            .AsNoTracking()
            .OrderBy(u => u.Nome)
            .ToListAsync(cancellationToken);
    }

    public async Task<UnidadeSaude?> ObterPorIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await dbContext.UnidadesSaude
            .FirstOrDefaultAsync(u => u.Id == id, cancellationToken);
    }

    public async Task AdicionarAsync(UnidadeSaude unidade, CancellationToken cancellationToken = default)
    {
        await dbContext.UnidadesSaude.AddAsync(unidade, cancellationToken);
    }

    public Task SalvarAlteracoesAsync(CancellationToken cancellationToken = default)
    {
        return dbContext.SaveChangesAsync(cancellationToken);
    }
}
