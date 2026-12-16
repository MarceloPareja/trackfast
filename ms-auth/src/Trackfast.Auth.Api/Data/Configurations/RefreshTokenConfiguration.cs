using ec.edu.espe.trackfast.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ec.edu.espe.trackfast.Data.Configurations;

public sealed class RefreshTokenConfiguration : IEntityTypeConfiguration<RefreshToken>
{
    public void Configure(EntityTypeBuilder<RefreshToken> builder)
    {
        builder.ToTable("refresh_token");
        builder.HasKey(token => token.Id);
        builder.Property(token => token.Version).IsRowVersion();

        builder.Property(token => token.Id).HasColumnName("id_token");
        builder.Property(token => token.IdCuenta).HasColumnName("id_cuenta");
        builder.Property(token => token.HashToken).HasColumnName("hash_token").HasMaxLength(128).IsRequired();
        builder.Property(token => token.Creado).HasColumnName("creado");
        builder.Property(token => token.Expira).HasColumnName("expira");
        builder.Property(token => token.Revocado).HasColumnName("revocado");

        builder.HasIndex(token => token.HashToken).IsUnique();

        builder.HasOne(token => token.Cuenta)
            .WithMany(cuenta => cuenta.RefreshTokens)
            .HasForeignKey(token => token.IdCuenta)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
