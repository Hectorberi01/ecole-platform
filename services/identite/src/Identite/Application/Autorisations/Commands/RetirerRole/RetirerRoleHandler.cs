using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;
using BuildingBlocks.Domain;
using Identite.Application.Abstractions;
using Identite.Domain.Autorisations;
using Identite.Domain.Comptes;

namespace Identite.Application.Autorisations.Commands.RetirerRole;

internal sealed class RetirerRoleHandler(IUtilisateurRepository utilisateurs, IUtilisateurCourant courant, TimeProvider temps)
    : ICommandHandler<RetirerRoleCommand, Result>
{
    public async Task<Result> Handle(RetirerRoleCommand request, CancellationToken cancellationToken)
    {
        var utilisateur = await utilisateurs.GetAsync(new UtilisateurId(request.UtilisateurId), cancellationToken);
        var ecole = new EcoleId(courant.RequireEcoleId());

        // Seules les attributions de l'école courante sont visibles.
        var attribution = utilisateur?.RolesDansLEcole(ecole).SingleOrDefault(a => a.Id.Value == request.AttributionId);
        if (utilisateur is null || attribution is null)
        {
            return Result.Failure(AutorisationsErrors.AttributionIntrouvable);
        }

        if (attribution.Role is Role.Fondateur or Role.Directeur && !courant.A(Roles.Fondateur))
        {
            return Result.Failure(IdentiteErrors.RoleReserveAuFondateur);
        }

        return utilisateur.RetirerRole(attribution.Id, temps);
    }
}
