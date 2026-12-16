using ec.edu.espe.trackfast.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ec.edu.espe.trackfast.Data.Configurations;

/// <summary>
/// Mapeo de <see cref="Cliente"/> a la tabla "clientes" de PostgreSQL.
/// Las propiedades heredadas de Persona se incluyen como columnas de esta
/// tabla; no existe una tabla para la clase base.
/// </summary>
public class ClienteConfiguration : IEntityTypeConfiguration<Cliente>
{
    public void Configure(EntityTypeBuilder<Cliente> entity)
    {
        entity.HasBaseType((Type?)null);
        entity.ToTable("clientes");

        entity.HasKey(e => e.Id);

        entity.Property(e => e.Id)
            .HasColumnName("id_cliente")
            .HasColumnType("uuid");

        entity.Property(e => e.Cedula)
            .HasColumnName("cedula")
            .IsRequired()
            .HasMaxLength(20);

        entity.HasIndex(e => e.Cedula)
            .IsUnique();

        entity.Property(e => e.Nombres)
            .HasColumnName("nombres")
            .IsRequired()
            .HasMaxLength(150);

        entity.Property(e => e.Apellidos)
            .HasColumnName("apellidos")
            .IsRequired()
            .HasMaxLength(150);

        entity.Property(e => e.Correo)
            .HasColumnName("correo")
            .IsRequired()
            .HasMaxLength(150);

        entity.Property(e => e.Celular)
            .HasColumnName("celular")
            .IsRequired()
            .HasMaxLength(20);

        entity.HasIndex(e => e.Celular)
            .IsUnique();

        entity.Property(e => e.DireccionEntrega)
            .HasColumnName("direccion_entrega")
            .IsRequired();

        entity.Property(e => e.DirLatitud)
            .HasColumnName("dir_latitud")
            .HasColumnType("decimal(10, 8)")
            .IsRequired();

        entity.Property(e => e.DirLongitud)
            .HasColumnName("dir_longitud")
            .HasColumnType("decimal(11, 8)")
            .IsRequired();

        entity.Property(e => e.CodIdentificacion)
            .HasColumnName("cod_identificacion")
            .IsRequired()
            .HasMaxLength(100);

        entity.HasIndex(e => e.CodIdentificacion)
            .IsUnique();
    }
}
