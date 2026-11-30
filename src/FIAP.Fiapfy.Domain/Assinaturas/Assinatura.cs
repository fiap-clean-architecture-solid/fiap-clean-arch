namespace FIAP.Fiapfy.Domain.Assinaturas;

public class Assinatura
{
    public Guid Id { get; private set; }
    public TipoAssinaturaEnum TipoAssinatura { get; private set; } = null!;


    private readonly Guid _usuarioId;

    public Assinatura(TipoAssinaturaEnum tipoAssinatura, Guid usuarioId, Guid? id = null)
    {
        Id = id ?? Guid.NewGuid();
        TipoAssinatura = tipoAssinatura;
        _usuarioId = usuarioId;
    }

    //EF
    private Assinatura() {}
}