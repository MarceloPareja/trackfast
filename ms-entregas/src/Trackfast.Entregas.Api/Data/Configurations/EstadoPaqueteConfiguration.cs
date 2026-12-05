using ec.edu.espe.trackfast.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ec.edu.espe.trackfast.Data.Configurations;

public sealed class EstadoPaqueteConfiguration : IEntityTypeConfiguration<EstadoPaquete>
{
    public void Configure(EntityTypeBuilder<EstadoPaquete> builder)
    {
        builder.ToTable("estado_paquete");
        builder.HasKey(estado => estado.Id);

        builder.Property(estado => estado.Id).HasColumnName("id_estado_paquete");
        builder.Property(estado => estado.IdPaqueteRef).HasColumnName("id_paquete_ref");
        builder.Property(estado => estado.IdEntregaRef).HasColumnName("id_entrega_ref");
        builder.Property(estado => estado.EstadoAnterior).HasColumnName("estado_anterior").HasMaxLength(32).IsRequired();
        builder.Property(estado => estado.EstadoNuevo).HasColumnName("estado_nuevo").HasMaxLength(32).IsRequired();
        builder.Property(estado => estado.Ocurrido).HasColumnName("ocurrido");

        builder.HasIndex(estado => estado.IdPaqueteRef);
    }
}
