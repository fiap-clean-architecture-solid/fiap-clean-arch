using ErrorOr;
using FIAP.Fiapfy.Application.Common.Interfaces;
using FIAP.Fiapfy.Application.Playlists.CriarPlaylist;
using FIAP.Fiapfy.Domain.Playlists;
using MediatR;

public class CriarPlaylistComandoHandler : IRequestHandler<CriarPlaylistCommand, ErrorOr<Playlist>>
{
    private readonly IPlaylistsRepository _playlistRepository;
    private readonly IAssinaturasRepository _assinaturaRepository;
    private readonly IUnitOfWork _unitOfWork;

    public CriarPlaylistComandoHandler(IUnitOfWork unitOfWork,
                                       IPlaylistsRepository playlistRepository,
                                       IAssinaturasRepository assinaturaRepository)
    {
        _unitOfWork = unitOfWork;
        _playlistRepository = playlistRepository;
        _assinaturaRepository = assinaturaRepository;
    }

    public async Task<ErrorOr<Playlist>> Handle(CriarPlaylistCommand request, CancellationToken cancellationToken)
    {
        var assinatura = await _assinaturaRepository.ObterPorIdAsync(request.AssinaturaId);

        if (assinatura is null)        
            return Error.NotFound("Assinatura não encontrada.");        

        var playlist = new Playlist(request.Nome, request.AssinaturaId);

        var adicionaPlaylist = assinatura.AdicionarPlaylist(playlist);
        if (adicionaPlaylist.IsError)
        {
            return adicionaPlaylist.Errors;
        }

        await _assinaturaRepository.AtualizarAsync(assinatura);
        await _playlistRepository.InserirAsync(playlist);
        await _unitOfWork.CommitAsync();

        return playlist;
    }
}