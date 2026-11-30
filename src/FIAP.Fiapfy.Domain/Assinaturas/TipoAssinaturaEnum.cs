using Ardalis.SmartEnum;

namespace FIAP.Fiapfy.Domain.Assinaturas;

public class TipoAssinaturaEnum : SmartEnum<TipoAssinaturaEnum>
{
    public static readonly TipoAssinaturaEnum Gratuita = new("Gratuita", 0);
    public static readonly TipoAssinaturaEnum Basica = new("Basica", 1);
    public static readonly TipoAssinaturaEnum Pro = new("Pro", 2);

    private TipoAssinaturaEnum(string name, int value) : base(name, value)
    {
    }
}