using ErrorOr;
using MediatR;

public record DeletarAssinaturaCommand(Guid AssinaturaId) 
								: IRequest<ErrorOr<Deleted>>;