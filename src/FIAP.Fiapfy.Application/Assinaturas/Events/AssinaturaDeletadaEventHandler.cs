using FIAP.Fiapfy.Application.Common.Interfaces;
using MediatR;

public class AssinaturaDeletadaEventHandler : INotificationHandler<AssinaturaDeletadaEvent>
{
    private readonly IAssinaturasRepository _assinaturasRepository;
    private readonly IUnitOfWork _unitOfWork;

    public AssinaturaDeletadaEventHandler(IAssinaturasRepository assinaturasRepository, IUnitOfWork unitOfWork)
    {
        _assinaturasRepository = assinaturasRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task Handle(AssinaturaDeletadaEvent notification, CancellationToken cancellationToken)
    {
        var assinaturasDeletar = await _assinaturasRepository.ObterPorIdAsync(notification.AssinaturaId)
            ?? throw new InvalidOperationException("Assinatura não encontrada para deletar.");

        await _assinaturasRepository.DeletarAsync(assinaturasDeletar);
        await _unitOfWork.CommitAsync();
    }
}