using ec.edu.espe.trackfast.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ec.edu.espe.trackfast.Data.Configurations;

public sealed class RecorridoConfiguration : IEntityTypeConfiguration<Recorrido>
{
    public void Configure(EntityTypeBuilder<Recorrido> builder)
    {
        builder.ToTable("recorrido");
        builder.HasKey(recorrido => recorrido.Id);

        builder.Property(recorrido => recorrido.Id).HasColumnName("id_recorrido");
        builder.Property(recorrido => recorrido.IdRepartidorRef).HasColumnName("id_repartidor_ref");
        builder.Property(recorrido => recorrido.Fecha).HasColumnName("fecha");
        builder.Property(recorrido => recorrido.Observaciones).HasColumnName("observaciones").HasMaxLength(500);
        builder.Property(recorrido => recorrido.Creado).HasColumnName("creado");

        builder.HasIndex(recorrido => new { recorrido.IdRepartidorRef, recorrido.Fecha });
    }
}
