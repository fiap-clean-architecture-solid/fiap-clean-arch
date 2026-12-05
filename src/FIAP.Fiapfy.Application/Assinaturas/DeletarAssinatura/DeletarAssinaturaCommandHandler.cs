using ErrorOr;
using FIAP.Fiapfy.Application.Common.Interfaces;
using MediatR;

public class DeletarAssinaturaCommandHandler
   : IRequestHandler<DeletarAssinaturaCommand, ErrorOr<Deleted>>
{
    private readonly IAssinaturasRepository _assinaturaRepository;
    private readonly IUsuariosRepository _usuariosRepository;
    private readonly IPlaylistsRepository _playlistsRepository;
    private readonly IUnitOfWork _unitOfWork;

    public DeletarAssinaturaCommandHandler(IAssinaturasRepository assinaturaRepository,
        IUsuariosRepository usuariosRepository,
        IPlaylistsRepository playlistsRepository,
        IUnitOfWork unitOfWork)
    {
        _assinaturaRepository = assinaturaRepository;
        _usuariosRepository = usuariosRepository;
        _playlistsRepository = playlistsRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<ErrorOr<Deleted>> Handle(DeletarAssinaturaCommand request, CancellationToken cancellationToken)
    {
        var assinatura = await _assinaturaRepository.ObterPorIdAsync(request.AssinaturaId);
        if (assinatura is null)
            return Error.NotFound(description: "Assinatura não encontrada");

        var usuario = await _usuariosRepository.ObterPorIdAsync(assinatura.UsuarioId);
        if (usuario is null)
            return Error.Unexpected(description: "Usuário não encontrado");

        usuario.DeletarAssinatura(assinatura.Id);

        await _usuariosRepository.AtualizarAsync(usuario);
        await _unitOfWork.CommitAsync();

        return Result.Deleted;
    }
}