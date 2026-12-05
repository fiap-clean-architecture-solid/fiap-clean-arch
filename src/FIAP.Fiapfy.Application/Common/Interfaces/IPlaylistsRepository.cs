using FIAP.Fiapfy.Domain.Playlists;

public interface IPlaylistsRepository
{
    Task<List<Playlist>> ObterPorAssinaturaIdAsync(Guid assinaturaId);
    Task InserirAsync(Playlist playlist);
    Task DeletarListaAsync(List<Playlist> playlists);
}