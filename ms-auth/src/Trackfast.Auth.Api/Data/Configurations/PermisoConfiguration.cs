using ec.edu.espe.trackfast.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ec.edu.espe.trackfast.Data.Configurations;

public sealed class PermisoConfiguration : IEntityTypeConfiguration<Permiso>
{
    public void Configure(EntityTypeBuilder<Permiso> builder)
    {
        builder.ToTable("permiso");
        builder.HasKey(permiso => permiso.Id);

        builder.Property(permiso => permiso.Id).HasColumnName("id_permiso");
        builder.Property(permiso => permiso.Codigo).HasColumnName("codigo").HasMaxLength(64).IsRequired();
        builder.Property(permiso => permiso.Descripcion).HasColumnName("descripcion").HasMaxLength(254);

        builder.HasIndex(permiso => permiso.Codigo).IsUnique();
    }
}
