using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FIAP.Fiapfy.Domain.Assinaturas;

public class AssinaturaConfiguration : IEntityTypeConfiguration<Assinatura>
{
    public void Configure(EntityTypeBuilder<Assinatura> builder)
    {
        builder.HasKey(a => a.Id);

        builder.Property(a => a.Id)
            .ValueGeneratedNever();

        builder.Property("_usuarioId")
            .HasColumnName("UsuarioId");

        builder.Property(a => a.TipoAssinatura)
            .HasConversion(
                tipoAssinatura => tipoAssinatura.Value,
                value => TipoAssinaturaEnum.FromValue(value));

        builder.Property<List<Guid>>("_playlistsIds")
            .HasColumnName("PlaylistIds")
            .HasListOfIdsConverter();
    }
}