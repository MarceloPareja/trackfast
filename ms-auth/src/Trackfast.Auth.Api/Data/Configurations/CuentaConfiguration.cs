using ec.edu.espe.trackfast.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ec.edu.espe.trackfast.Data.Configurations;

public sealed class CuentaConfiguration : IEntityTypeConfiguration<Cuenta>
{
    public void Configure(EntityTypeBuilder<Cuenta> builder)
    {
        builder.ToTable("cuenta");
        builder.HasKey(cuenta => cuenta.Id);

        builder.Property(cuenta => cuenta.Id).HasColumnName("id_cuenta");
        builder.Property(cuenta => cuenta.Usuario).HasColumnName("usuario").HasMaxLength(64).IsRequired();
        builder.Property(cuenta => cuenta.HashClave).HasColumnName("hash_clave").HasMaxLength(512).IsRequired();
        builder.Property(cuenta => cuenta.Correo).HasColumnName("correo").HasMaxLength(254).IsRequired();
        builder.Property(cuenta => cuenta.IdRol).HasColumnName("id_rol");
        builder.Property(cuenta => cuenta.Activa).HasColumnName("activa");
        builder.Property(cuenta => cuenta.CodigoEmpleadoRef).HasColumnName("codigo_empleado_ref").HasMaxLength(32);
        builder.Property(cuenta => cuenta.UltimoInicioSesion).HasColumnName("ultimo_inicio_sesion");
        builder.Property(cuenta => cuenta.Creada).HasColumnName("creada");

        builder.HasIndex(cuenta => cuenta.Usuario).IsUnique();
        builder.HasIndex(cuenta => cuenta.Correo).IsUnique();
        builder.HasIndex(cuenta => cuenta.CodigoEmpleadoRef);

        builder.HasOne(cuenta => cuenta.Rol)
            .WithMany(rol => rol.Cuentas)
            .HasForeignKey(cuenta => cuenta.IdRol)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
