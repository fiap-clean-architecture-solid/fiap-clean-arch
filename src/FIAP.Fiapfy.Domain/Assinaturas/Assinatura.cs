using ErrorOr;
using FIAP.Fiapfy.Domain.Playlists;

namespace FIAP.Fiapfy.Domain.Assinaturas;

public class Assinatura
{
    public Guid Id { get; private set; }
    public TipoAssinaturaEnum TipoAssinatura { get; private set; } = null!;


    private readonly List<Guid> _playlistsIds = new();


    public Guid UsuarioId { get; }

    public Assinatura(TipoAssinaturaEnum tipoAssinatura, Guid usuarioId, Guid? id = null)
    {
        Id = id ?? Guid.NewGuid();
        TipoAssinatura = tipoAssinatura;
        UsuarioId = usuarioId;
    }

    //EF
    private Assinatura() {}



    public ErrorOr<Success> AdicionarPlaylist(Playlist playlist)
    {
        if (playlist.AssinaturaId != Id)    
            throw new InvalidOperationException("A playlist não pertence a esta assinatura.");    

        if (_playlistsIds.Count >= TipoAssinatura.LimitePlaylist)    
            return AssinaturaErrors.NaoPodeAdicionarMaisPlaylistsQueAAssinaturaPermite;     

        _playlistsIds.Add(playlist.Id);
        
        return Result.Success;
    }

}