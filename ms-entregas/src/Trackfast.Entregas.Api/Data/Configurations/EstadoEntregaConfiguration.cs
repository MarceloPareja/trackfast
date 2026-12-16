using ec.edu.espe.trackfast.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ec.edu.espe.trackfast.Data.Configurations;

public sealed class EstadoEntregaConfiguration : IEntityTypeConfiguration<EstadoEntrega>
{
    public void Configure(EntityTypeBuilder<EstadoEntrega> builder)
    {
        builder.ToTable("estado_entrega");
        builder.HasKey(estado => estado.Id);

        builder.Property(estado => estado.Id).HasColumnName("id_estado_entrega").ValueGeneratedNever();
        builder.Property(estado => estado.IdEntrega).HasColumnName("id_entrega");
        builder.Property(estado => estado.EstadoAnterior).HasColumnName("estado_anterior").HasMaxLength(32).IsRequired();
        builder.Property(estado => estado.EstadoNuevo).HasColumnName("estado_nuevo").HasMaxLength(32).IsRequired();
        builder.Property(estado => estado.Ocurrido).HasColumnName("ocurrido");

        builder.HasIndex(estado => estado.IdEntrega);

        builder.HasOne(estado => estado.Entrega)
            .WithMany(entrega => entrega.Estados)
            .HasForeignKey(estado => estado.IdEntrega)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
