using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Domain.Results;
using BuildingBlocks.Domain;
using Identite.Application.Abstractions;
using Identite.Domain.Autorisations;
using Identite.Domain.Comptes;

namespace Identite.Application.Autorisations.Commands.AttribuerRolePoste;

internal sealed class AttribuerRolePosteHandler(IUtilisateurRepository utilisateurs, TimeProvider temps)
    : ICommandHandler<AttribuerRolePosteCommand, Result>
{
    public async Task<Result> Handle(AttribuerRolePosteCommand request, CancellationToken cancellationToken)
    {
        // Entretien, gardiennage : pas d'accès à l'application.
        if (RoleDuPoste(request.TypePoste) is not { } role)
        {
            return Result.Success();
        }

        var utilisateur = await utilisateurs.GetAsync(new UtilisateurId(request.UtilisateurId), cancellationToken);
        if (utilisateur is null)
        {
            return Result.Failure(IdentiteErrors.UtilisateurIntrouvable);
        }

        var attribution = utilisateur.AttribuerRole(role, Portee.DeLEcole(new EcoleId(request.EcoleId)), temps);
        return attribution.IsSuccess || attribution.Error == AutorisationsErrors.RoleDejaAttribue
            ? Result.Success()
            : Result.Failure(attribution.Error);
    }

    /// <summary>Rôles accordés par un poste : retirés au départ du personnel.</summary>
    internal static readonly IReadOnlySet<Role> RolesDePoste = new HashSet<Role>
    {
        Role.Enseignant, Role.Directeur, Role.Censeur, Role.Secretaire, Role.Intendant, Role.Comptable, Role.Surveillant, Role.Caissier,
    };

    /// <summary>TypePoste de RH (Rh.Contracts) : Enseignant, Direction, Censorat, Secretariat, Intendance, Comptabilite, Surveillance...</summary>
    internal static Role? RoleDuPoste(string typePoste) => typePoste switch
    {
        "Enseignant" => Role.Enseignant,
        "Direction" => Role.Directeur,
        "Censorat" => Role.Censeur,
        "Secretariat" => Role.Secretaire,
        "Intendance" => Role.Intendant,
        "Comptabilite" => Role.Comptable,
        "Caisse" => Role.Caissier,
        "Surveillance" => Role.Surveillant,
        _ => null,
    };
}
