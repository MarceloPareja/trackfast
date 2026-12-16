using ec.edu.espe.trackfast.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ec.edu.espe.trackfast.Data.Configurations;

public sealed class RepartidorConfiguration : IEntityTypeConfiguration<Repartidor>
{
    public void Configure(EntityTypeBuilder<Repartidor> entity)
    {
        entity.HasBaseType((Type?)null);
        entity.ToTable("repartidores");
        entity.HasKey(x => x.Id);
        entity.Property(x => x.Id).HasColumnName("id_repartidor");
        entity.Property(x => x.Cedula).HasColumnName("cedula").HasMaxLength(20);
        entity.Property(x => x.Nombres).HasColumnName("nombres").HasMaxLength(150);
        entity.Property(x => x.Apellidos).HasColumnName("apellidos").HasMaxLength(150);
        entity.Property(x => x.Correo).HasColumnName("correo").HasMaxLength(150);
        entity.Property(x => x.Celular).HasColumnName("celular").HasMaxLength(20);
        entity.Property(x => x.CodigoEmpleado).HasColumnName("cod_empleado").HasMaxLength(64);
        entity.Property(x => x.CapacidadMaxima).HasColumnName("max_entregas");
        entity.Property(x => x.Disponible).HasColumnName("disponible");
        entity.HasIndex(x => x.Cedula).IsUnique();
        entity.HasIndex(x => x.Celular).IsUnique();
        entity.HasIndex(x => x.Correo).IsUnique();
        entity.HasIndex(x => x.CodigoEmpleado).IsUnique();
    }
}

public sealed class PaqueteConfiguration : IEntityTypeConfiguration<Paquete>
{
    public void Configure(EntityTypeBuilder<Paquete> entity)
    {
        entity.ToTable("paquetes");
        entity.HasKey(x => x.Id);
        entity.Property(x => x.Id).HasColumnName("id_paquete");
        entity.Property(x => x.IdClienteRef).HasColumnName("id_cliente");
        entity.Property(x => x.Descripcion).HasColumnName("descripcion").HasMaxLength(128);
        entity.Property(x => x.Detalle).HasColumnName("detalle");
        entity.Property(x => x.InstruccionesManejo).HasColumnName("instrucc_adicionales");
        entity.Property(x => x.CodGuia).HasColumnName("cod_guia").HasMaxLength(32);
        entity.HasIndex(x => x.CodGuia).IsUnique();
        entity.HasOne<Cliente>().WithMany().HasForeignKey(x => x.IdClienteRef).OnDelete(DeleteBehavior.Restrict);
    }
}
