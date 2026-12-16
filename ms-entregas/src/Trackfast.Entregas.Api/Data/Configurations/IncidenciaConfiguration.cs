using ec.edu.espe.trackfast.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ec.edu.espe.trackfast.Data.Configurations;

public sealed class IncidenciaConfiguration : IEntityTypeConfiguration<Incidencia>
{
    public void Configure(EntityTypeBuilder<Incidencia> builder)
    {
        builder.ToTable("incidencia");
        builder.HasKey(incidencia => incidencia.Id);

        builder.Property(incidencia => incidencia.Id).HasColumnName("id_incidencia").ValueGeneratedNever();
        builder.Property(incidencia => incidencia.IdEntrega).HasColumnName("id_entrega");
        builder.Property(incidencia => incidencia.Tipo).HasColumnName("tipo").HasMaxLength(64).IsRequired();
        builder.Property(incidencia => incidencia.Observaciones).HasColumnName("observaciones").HasMaxLength(500);
        builder.Property(incidencia => incidencia.Reportada).HasColumnName("reportada");

        builder.HasIndex(incidencia => incidencia.IdEntrega);

        builder.HasOne(incidencia => incidencia.Entrega)
            .WithMany(entrega => entrega.Incidencias)
            .HasForeignKey(incidencia => incidencia.IdEntrega)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
