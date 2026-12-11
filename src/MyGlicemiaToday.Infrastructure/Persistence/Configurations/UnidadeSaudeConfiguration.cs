using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using MyGlicemiaToday.Domain.Entities;

namespace MyGlicemiaToday.Infrastructure.Persistence.Configurations;

public sealed class UnidadeSaudeConfiguration : IEntityTypeConfiguration<UnidadeSaude>
{
    public void Configure(EntityTypeBuilder<UnidadeSaude> builder)
    {
        builder.ToTable("UnidadesSaude");

        builder.HasKey(u => u.Id);

        builder.Property(u => u.Nome)
            .IsRequired()
            .HasMaxLength(120);

        builder.Property(u => u.CodigoCnes)
            .HasMaxLength(20);

        builder.Property(u => u.Cidade)
            .HasMaxLength(80);

        builder.Property(u => u.Uf)
            .HasMaxLength(2);

        builder.Property(u => u.Ativa)
            .IsRequired();

        builder.Property(u => u.CriadoEm)
            .HasConversion<DateTimeOffsetToBinaryConverter>()
            .IsRequired();
    }
}
