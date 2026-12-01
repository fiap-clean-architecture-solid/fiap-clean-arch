using Ardalis.SmartEnum;

namespace FIAP.Fiapfy.Domain.Assinaturas;

public class TipoAssinaturaEnum : SmartEnum<TipoAssinaturaEnum>
{
    public static readonly TipoAssinaturaEnum Gratuita = new("Gratuita", 0, 2);
    public static readonly TipoAssinaturaEnum Basica = new("Basica", 1, 5);
    public static readonly TipoAssinaturaEnum Pro = new("Pro", 2, 10);

    public readonly int LimitePlaylist;

    private TipoAssinaturaEnum(string name, int value, int limitePlaylist) : base(name, value)
    {
        LimitePlaylist = limitePlaylist;
    }
}