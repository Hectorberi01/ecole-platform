using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;
using BuildingBlocks.Domain;
using Identite.Application.Abstractions;
using Identite.Domain.Comptes;

namespace Identite.Application.Comptes.Commands.DebloquerUtilisateur;

internal sealed class DebloquerUtilisateurHandler(IUtilisateurRepository utilisateurs, IUtilisateurCourant courant, TimeProvider temps)
    : ICommandHandler<DebloquerUtilisateurCommand, Result>
{
    public async Task<Result> Handle(DebloquerUtilisateurCommand request, CancellationToken cancellationToken)
    {
        var utilisateur = await utilisateurs.GetAsync(new UtilisateurId(request.UtilisateurId), cancellationToken);
        if (utilisateur is null || utilisateur.RolesDansLEcole(new EcoleId(courant.RequireEcoleId())).Count == 0)
        {
            return Result.Failure(IdentiteErrors.UtilisateurIntrouvable);
        }

        return utilisateur.Debloquer(temps);
    }
}
