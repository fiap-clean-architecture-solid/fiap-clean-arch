using ErrorOr;
using FIAP.Fiapfy.Application.Common.Interfaces;
using FIAP.Fiapfy.Domain.Assinaturas;
using MediatR;

namespace FIAP.Fiapfy.Application.Assinaturas.CriarAssinatura;

public class CriarAssinaturaCommandHandler : IRequestHandler<CriarAssinaturaCommand, ErrorOr<Assinatura>>
{
    private readonly IAssinaturasRepository _assinaturaRepository;
    private readonly IUsuariosRepository _usuarioRepository;
    private readonly IUnitOfWork _unitOfWork;

    public CriarAssinaturaCommandHandler(IAssinaturasRepository assinaturaRepository, IUnitOfWork unitOfWork, IUsuariosRepository usuarioRepository)
    {
        _assinaturaRepository = assinaturaRepository;
        _unitOfWork = unitOfWork;
        _usuarioRepository = usuarioRepository;
    }

    public async Task<ErrorOr<Assinatura>> Handle(CriarAssinaturaCommand request, CancellationToken cancellationToken)
    {
        var usuario = await _usuarioRepository.ObterPorIdAsync(request.UsuarioId);
        if (usuario is null)
            return Error.NotFound(description: "Usuário não encontrado");

        //Criando Assinatura
        var assinatura = new Assinatura(request.TipoAssinatura, request.UsuarioId);

        var resultadoInserirAssinatura = usuario.InserirAssinatura(assinatura.Id);
        if (resultadoInserirAssinatura.IsError)
            return resultadoInserirAssinatura.Errors;

        await _assinaturaRepository.InserirAsync(assinatura);
        await _usuarioRepository.AtualizarAsync(usuario);
        await _unitOfWork.CommitAsync();

        return assinatura;
    }
}