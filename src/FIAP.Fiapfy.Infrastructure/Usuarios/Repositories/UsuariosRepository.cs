using Fiap.Fiapfy.Domain.Usuarios;
using Microsoft.EntityFrameworkCore;

public class UsuariosRepository : IUsuariosRepository
{
    private readonly FiapfyDbContext _context;

    public UsuariosRepository(FiapfyDbContext context)
    {
        _context = context;
    }

    public async Task<Usuario?> ObterPorIdAsync(Guid id)
    {
        return await _context.Usuarios.FirstOrDefaultAsync(u => u.Id == id);
    }

    public Task AtualizarAsync(Usuario usuario)
    {
        _context.Usuarios.Update(usuario);
        return Task.CompletedTask;
    }
}