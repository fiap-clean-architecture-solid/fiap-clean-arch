using FIAP.Fiapfy.Domain.Playlists;

public interface IPlaylistsRepository
{
    Task InserirAsync(Playlist playlist);
}