using Microsoft.AspNetCore.Mvc;
using FIAP.Fiapfy.Contracts.Assinaturas;
using FIAP.Fiapfy.Application.Assinaturas.CriarAssinatura;
using MediatR;
using Ardalis.SmartEnum;

namespace FIAP.Fiapfy.Api.Controllers;

[Route("[controller]")]
public class AssinaturasController : ApiController
{
    private readonly ISender _mediator;

    public AssinaturasController(ISender mediator)
    {
        _mediator = mediator;
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> ObterAssinatura(Guid id)
    {
        var query = new ObterAssinaturaQuery(id);

        var assinaturas = await _mediator.Send(query);

        return assinaturas.MatchFirst(
            assinatura => Ok(new AssinaturaResponse(assinatura.Id, Enum.Parse<TipoAssinaturaEnum>(assinatura.TipoAssinatura.Name))),
            error => Problem()
        );
    }


    [HttpPost]
    public async Task<IActionResult> CriarAssinatura(CriarAssinaturaRequest request)
    {
        if (!Domain.Assinaturas.TipoAssinaturaEnum
                    .TryFromName(request.TipoAssinatura.ToString(), out var tipoAssinatura))
        {
            return Problem(
                detail: $"Tipo de assinatura '{request.TipoAssinatura}' não é válido.",
              statusCode: StatusCodes.Status400BadRequest);
        }

        var command = new CriarAssinaturaCommand(tipoAssinatura, request.UsuarioId);

        var criarAssinaturaResultado = await _mediator.Send(command);

        return criarAssinaturaResultado.MatchFirst(
            assinatura => CreatedAtAction(nameof(ObterAssinatura),
                                          new { id = assinatura.Id },
                                          new AssinaturaResponse(assinatura.Id, request.TipoAssinatura)),
            error => Problem()
        );
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> DeletarAssinaturaAsync(Guid id)
    {
        var comando = new DeletarAssinaturaCommand(id);
        var deletarAssinaturaResultado = await _mediator.Send(comando);

        return deletarAssinaturaResultado.Match(
            _ => NoContent(),
            Problem);
    }
}