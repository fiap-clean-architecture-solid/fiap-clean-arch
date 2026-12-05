using FIAP.Fiapfy.Application.Common.Interfaces;
using MediatR;

namespace Fiap.Fiapfy.Application.Playlists.Events;

public class AssinaturaDeletadaEventHandler : INotificationHandler<AssinaturaDeletadaEvent>
{
    private readonly IPlaylistsRepository _playlistsRepository;
    private readonly IUnitOfWork _unitOfWork;

    public AssinaturaDeletadaEventHandler(IPlaylistsRepository playlistsRepository, IUnitOfWork unitOfWork)
    {
        _playlistsRepository = playlistsRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task Handle(AssinaturaDeletadaEvent notification, CancellationToken cancellationToken)
    {
        var playlistsDeletar = await _playlistsRepository.ObterPorAssinaturaIdAsync(notification.AssinaturaId);

        await _playlistsRepository.DeletarListaAsync(playlistsDeletar);
        await _unitOfWork.CommitAsync();
    }
}