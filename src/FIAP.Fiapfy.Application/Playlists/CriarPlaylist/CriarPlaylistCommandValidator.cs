using FluentValidation;

namespace FIAP.Fiapfy.Application.Playlists.CriarPlaylist;

public class CriarPlaylistCommandValidator : AbstractValidator<CriarPlaylistCommand>
{
    public CriarPlaylistCommandValidator()
    {
        RuleFor(x => x.Nome)
            .NotEmpty().WithMessage("O nome da playlist é obrigatório.")
            .MinimumLength(3).WithMessage("O nome da playlist deve ter pelo menos 3 caracteres.")
            .MaximumLength(100).WithMessage("O nome da playlist não pode exceder 100 caracteres.");
    }
}