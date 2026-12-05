using FIAP.Fiapfy.Domain.Playlists;
using Microsoft.EntityFrameworkCore;

public class PlaylistsRepository : IPlaylistsRepository
{
    private readonly FiapfyDbContext _context;

    public PlaylistsRepository(FiapfyDbContext context)
    {
        _context = context;
    }

    public async Task<List<Playlist>> ObterPorAssinaturaIdAsync(Guid assinaturaId)
    {
        return await _context.Playlists
            .Where(p => p.AssinaturaId == assinaturaId)
            .ToListAsync();
    }

    public async Task InserirAsync(Playlist playlist)
    {
        await _context.Playlists.AddAsync(playlist);
    }

    public async Task DeletarListaAsync(List<Playlist> playlists)
    {
        _context.Playlists.RemoveRange(playlists);
        await Task.CompletedTask;
    }
}