using ErrorOr;

public static class AssinaturaErrors
{
    public static readonly Error NaoPodeAdicionarMaisPlaylistsQueAAssinaturaPermite = Error.Validation(
        code: "Assinatura.NaoPodeAdicionarMaisPlaylistsQueAAssinaturaPermite",
        description: "O limite de playlists para o tipo de assinatura foi atingido.");
}