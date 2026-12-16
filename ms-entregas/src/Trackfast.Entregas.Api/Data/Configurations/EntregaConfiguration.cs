using ec.edu.espe.trackfast.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ec.edu.espe.trackfast.Data.Configurations;

public sealed class EntregaConfiguration : IEntityTypeConfiguration<Entrega>
{
    public void Configure(EntityTypeBuilder<Entrega> builder)
    {
        builder.ToTable("entrega");
        builder.HasKey(entrega => entrega.Id);
        builder.Property(entrega => entrega.Version).IsRowVersion();

        builder.Property(entrega => entrega.Id).HasColumnName("id_entrega");
        builder.Property(entrega => entrega.IdRecorrido).HasColumnName("id_recorrido");
        builder.Property(entrega => entrega.IdPaqueteRef).HasColumnName("id_paquete_ref");
        builder.Property(entrega => entrega.IdClienteRef).HasColumnName("id_cliente_ref");
        builder.Property(entrega => entrega.Estado).HasColumnName("estado").HasMaxLength(32).IsRequired();
        builder.Property(entrega => entrega.Asignada).HasColumnName("asignada");
        builder.Property(entrega => entrega.Inicio).HasColumnName("inicio");
        builder.Property(entrega => entrega.Fin).HasColumnName("fin");
        builder.Property(entrega => entrega.CodigoConfirmacion)
            .HasColumnName("codigo_confirmacion").HasMaxLength(64).IsRequired();

        builder.HasIndex(entrega => entrega.IdPaqueteRef).IsUnique()
            .HasFilter("estado NOT IN ('Completada', 'Cancelada')");
        builder.HasIndex(entrega => entrega.CodigoConfirmacion).IsUnique();
        builder.Property(entrega => entrega.CodigoRastreo).HasColumnName("codigo_rastreo").HasMaxLength(64).IsRequired();
        builder.HasIndex(entrega => entrega.CodigoRastreo).IsUnique();

        builder.HasOne(entrega => entrega.Recorrido)
            .WithMany(recorrido => recorrido.Entregas)
            .HasForeignKey(entrega => entrega.IdRecorrido)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
