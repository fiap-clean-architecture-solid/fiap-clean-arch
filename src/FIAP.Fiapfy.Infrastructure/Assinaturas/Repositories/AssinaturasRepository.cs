using FIAP.Fiapfy.Application.Common.Interfaces;
using FIAP.Fiapfy.Domain.Assinaturas;

public class AssinaturaRepository : IAssinaturasRepository
{
    public readonly FiapfyDbContext _context;

    public AssinaturaRepository(FiapfyDbContext context)
    {
        _context = context;
    }

    public async Task<Assinatura?> ObterPorIdAsync(Guid id)
    {
        return await _context.Assinaturas.FindAsync(id);
    }

    public async Task InserirAsync(Assinatura assinatura)
    {
        await _context.Assinaturas.AddAsync(assinatura);
    }

    public async Task AtualizarAsync(Assinatura assinatura)
    {
        _context.Assinaturas.Update(assinatura);
        await Task.CompletedTask;
    }

    public async Task DeletarAsync(Assinatura assinatura)
    {
        _context.Assinaturas.Remove(assinatura);
        await Task.CompletedTask;
    }
}