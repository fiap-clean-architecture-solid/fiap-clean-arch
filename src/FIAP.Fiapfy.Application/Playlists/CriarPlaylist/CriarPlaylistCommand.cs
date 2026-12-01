using ErrorOr;
using FIAP.Fiapfy.Domain.Playlists;
using MediatR;

public record CriarPlaylistCommand(string Nome, Guid AssinaturaId) 
										: IRequest<ErrorOr<Playlist>>;