using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using MyGlicemiaToday.Domain.Entities;

namespace MyGlicemiaToday.Infrastructure.Persistence.Configurations;

public sealed class PacienteConfiguration : IEntityTypeConfiguration<Paciente>
{
    public void Configure(EntityTypeBuilder<Paciente> builder)
    {
        builder.ToTable("Pacientes");

        builder.HasKey(p => p.Id);

        builder.Property(p => p.UnidadeSaudeId)
            .IsRequired();

        builder.Property(p => p.Nome)
            .IsRequired()
            .HasMaxLength(120);

        builder.Property(p => p.Prontuario)
            .HasMaxLength(40);

        builder.HasOne(p => p.UnidadeSaude)
            .WithMany()
            .HasForeignKey(p => p.UnidadeSaudeId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(p => p.UnidadeSaudeId);

        builder.Property(p => p.DataNascimento);

        builder.Property(p => p.TipoPerfil)
            .IsRequired();

        builder.Property(p => p.MetaMinimaMgDl)
            .IsRequired();

        builder.Property(p => p.MetaMaximaMgDl)
            .IsRequired();

        builder.Property(p => p.Observacoes)
            .HasMaxLength(500);

        builder.Property(p => p.CriadoEm)
            .HasConversion<DateTimeOffsetToBinaryConverter>()
            .IsRequired();

        builder.HasMany(p => p.Afericoes)
            .WithOne()
            .HasForeignKey(a => a.PacienteId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Navigation(p => p.Afericoes)
            .UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}
