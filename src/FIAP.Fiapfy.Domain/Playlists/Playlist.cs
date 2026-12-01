namespace FIAP.Fiapfy.Domain.Playlists;

public class Playlist
{
    public Guid Id { get; }
    public string Nome { get; private set; } = null!;

    public Guid AssinaturaId { get; private set; }

    public Playlist(string nome, Guid assinaturaId, Guid? id = null)
    {
        Id = id ?? Guid.NewGuid();
        Nome = nome;
        AssinaturaId = assinaturaId;
    }

    //EF
    private Playlist() { }
}