using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using MyGlicemiaToday.Domain.Entities;

namespace MyGlicemiaToday.Infrastructure.Persistence.Configurations;

public sealed class AfericaoGlicemiaConfiguration : IEntityTypeConfiguration<AfericaoGlicemia>
{
    public void Configure(EntityTypeBuilder<AfericaoGlicemia> builder)
    {
        builder.ToTable("AfericoesGlicemia");

        builder.HasKey(a => a.Id);

        builder.Property(a => a.PacienteId)
            .IsRequired();

        builder.Property(a => a.ValorMgDl)
            .IsRequired();

        builder.Property(a => a.DataHoraAfericao)
            .HasConversion<DateTimeOffsetToBinaryConverter>()
            .IsRequired();

        builder.Property(a => a.Momento)
            .IsRequired();

        builder.Property(a => a.Observacao)
            .HasMaxLength(300);

        builder.Property(a => a.RegistradoEm)
            .HasConversion<DateTimeOffsetToBinaryConverter>()
            .IsRequired();

        builder.HasIndex(a => new { a.PacienteId, a.DataHoraAfericao });
    }
}
