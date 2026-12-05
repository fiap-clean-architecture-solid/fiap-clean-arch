using FIAP.Fiapfy.Domain.Assinaturas;

namespace FIAP.Fiapfy.Application.Common.Interfaces;

public interface IAssinaturasRepository
{
    Task<Assinatura?> ObterPorIdAsync(Guid id);
    Task InserirAsync(Assinatura assinatura);
    Task AtualizarAsync(Assinatura assinatura);   
    Task DeletarAsync(Assinatura assinatura);  
}