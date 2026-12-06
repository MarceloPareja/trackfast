using ec.edu.espe.trackfast.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ec.edu.espe.trackfast.Data.Configurations;

public sealed class RolPermisoConfiguration : IEntityTypeConfiguration<RolPermiso>
{
    public void Configure(EntityTypeBuilder<RolPermiso> builder)
    {
        builder.ToTable("rol_permiso");
        builder.HasKey(rolPermiso => new { rolPermiso.IdRol, rolPermiso.IdPermiso });

        builder.Property(rolPermiso => rolPermiso.IdRol).HasColumnName("id_rol");
        builder.Property(rolPermiso => rolPermiso.IdPermiso).HasColumnName("id_permiso");

        builder.HasOne(rolPermiso => rolPermiso.Rol)
            .WithMany(rol => rol.RolesPermisos)
            .HasForeignKey(rolPermiso => rolPermiso.IdRol)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(rolPermiso => rolPermiso.Permiso)
            .WithMany(permiso => permiso.RolesPermisos)
            .HasForeignKey(rolPermiso => rolPermiso.IdPermiso)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
