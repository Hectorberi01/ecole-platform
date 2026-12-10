using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Domain.Results;
using Microsoft.Extensions.Options;

namespace Identite.Application.Sessions.Commands.ConnexionDev;

internal sealed class ConnexionDevHandler(IOptions<DemoOptions> demo) : ICommandHandler<ConnexionDevCommand, Result<SessionDto>>
{
    public Task<Result<SessionDto>> Handle(ConnexionDevCommand request, CancellationToken cancellationToken)
    {
        var affiliations = demo.Value.Ecoles
            .Select(e => new AffiliationDto(e.TenantId, e.Nom, e.Slug, request.Roles))
            .ToList();
        if (affiliations.Count == 0)
        {
            return Task.FromResult(Result.Failure<SessionDto>(Error.NotFound("demo.aucune-ecole", "Aucune école de démonstration configurée.")));
        }

        var utilisateurId = $"dev-{request.Nom.Trim().ToLowerInvariant().Replace(' ', '-')}";
        return Task.FromResult(Result.Success(new SessionDto(utilisateurId, request.Nom.Trim(), affiliations)));
    }
}
