using FIAP.Fiapfy.Domain.Playlists;

public class PlaylistsRepository : IPlaylistsRepository
{
    private readonly FiapfyDbContext _context;

    public PlaylistsRepository(FiapfyDbContext context)
    {
        _context = context;
    }

    public async Task InserirAsync(Playlist playlist)
    {
        await _context.Playlists.AddAsync(playlist);
    }
}