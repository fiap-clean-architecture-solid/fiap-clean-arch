using Fiap.Fiapfy.Domain.Usuarios;

public interface IUsuariosRepository
{
    Task<Usuario?> ObterPorIdAsync(Guid id);
    Task AtualizarAsync(Usuario usuario);
}