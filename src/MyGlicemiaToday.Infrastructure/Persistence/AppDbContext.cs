using Microsoft.EntityFrameworkCore;
using MyGlicemiaToday.Application.Common;
using MyGlicemiaToday.Domain.Entities;

namespace MyGlicemiaToday.Infrastructure.Persistence;

public sealed class AppDbContext(
    DbContextOptions<AppDbContext> options,
    ITenantContext tenantContext) : DbContext(options)
{
    public DbSet<UnidadeSaude> UnidadesSaude => Set<UnidadeSaude>();
    public DbSet<Paciente> Pacientes => Set<Paciente>();
    public DbSet<AfericaoGlicemia> AfericoesGlicemia => Set<AfericaoGlicemia>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);

        modelBuilder.Entity<Paciente>()
            .HasQueryFilter(p => !tenantContext.UnidadeSaudeId.HasValue || p.UnidadeSaudeId == tenantContext.UnidadeSaudeId.Value);

        base.OnModelCreating(modelBuilder);
    }
}
