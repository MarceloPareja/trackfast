using ec.edu.espe.trackfast.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ec.edu.espe.trackfast.Data.Configurations;

public sealed class RolConfiguration : IEntityTypeConfiguration<Rol>
{
    public void Configure(EntityTypeBuilder<Rol> builder)
    {
        builder.ToTable("rol");
        builder.HasKey(rol => rol.Id);

        builder.Property(rol => rol.Id).HasColumnName("id_rol");
        builder.Property(rol => rol.Nombre).HasColumnName("nombre").HasMaxLength(32).IsRequired();
        builder.Property(rol => rol.Descripcion).HasColumnName("descripcion").HasMaxLength(254);

        builder.HasIndex(rol => rol.Nombre).IsUnique();
    }
}
