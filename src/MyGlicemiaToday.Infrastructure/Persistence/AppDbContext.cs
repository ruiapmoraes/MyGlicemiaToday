using Microsoft.EntityFrameworkCore;
using MyGlicemiaToday.Domain.Entities;

namespace MyGlicemiaToday.Infrastructure.Persistence;

public sealed class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Paciente> Pacientes => Set<Paciente>();
    public DbSet<AfericaoGlicemia> AfericoesGlicemia => Set<AfericaoGlicemia>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
        base.OnModelCreating(modelBuilder);
    }
}
