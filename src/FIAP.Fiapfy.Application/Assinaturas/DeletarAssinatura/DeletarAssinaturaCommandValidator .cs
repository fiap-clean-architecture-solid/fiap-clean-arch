using FluentValidation;

public class DeletarAssinaturaCommandValidator : AbstractValidator<DeletarAssinaturaCommand>
{
    public DeletarAssinaturaCommandValidator()
    {
        RuleFor(x => x.AssinaturaId)
                .NotEmpty()
                .WithMessage("Id da assinatura é obrigatório.");
    }
}