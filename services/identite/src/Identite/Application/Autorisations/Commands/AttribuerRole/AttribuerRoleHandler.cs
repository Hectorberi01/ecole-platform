using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;
using BuildingBlocks.Domain;
using Identite.Application.Abstractions;
using Identite.Application.Echanges;
using Identite.Domain.Autorisations;
using Identite.Domain.Comptes;

namespace Identite.Application.Autorisations.Commands.AttribuerRole;

internal sealed class AttribuerRoleHandler(IUtilisateurRepository utilisateurs, IUtilisateurCourant courant, TimeProvider temps)
    : ICommandHandler<AttribuerRoleCommand, Result<Guid>>
{
    public async Task<Result<Guid>> Handle(AttribuerRoleCommand request, CancellationToken cancellationToken)
    {
        var role = request.Role.VersDomaine();
        if (role == Role.AdministrateurPlateforme)
        {
            return IdentiteErrors.RoleNonAttribuable;
        }

        if (role is Role.Fondateur or Role.Directeur && !courant.A(Roles.Fondateur))
        {
            return IdentiteErrors.RoleReserveAuFondateur;
        }

        var utilisateur = await utilisateurs.GetAsync(new UtilisateurId(request.UtilisateurId), cancellationToken);
        if (utilisateur is null)
        {
            return IdentiteErrors.UtilisateurIntrouvable;
        }

        var ecole = new EcoleId(courant.RequireEcoleId());
        var portee = request.ClasseId is { } classe ? Portee.DeLaClasse(ecole, classe) : Portee.DeLEcole(ecole);
        var attribution = utilisateur.AttribuerRole(role, portee, temps);
        return attribution.IsSuccess ? attribution.Value.Value : attribution.Error;
    }
}
