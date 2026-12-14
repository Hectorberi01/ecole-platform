using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain;
using BuildingBlocks.Domain.Results;
using Identite.Domain.Autorisations;
using Identite.Domain.Comptes;

namespace Identite.Application.Comptes;

/// <summary>
/// Compte que l'école courante peut réinitialiser, désactiver ou réactiver :
/// tous ses rôles sont dans cette école, ce n'est pas le compte courant, et un compte de direction est réservé au fondateur.
/// </summary>
internal static class CompteGere
{
    public static Result Verifier(Utilisateur? utilisateur, IUtilisateurCourant courant)
    {
        var ecole = new EcoleId(courant.RequireEcoleId());
        if (utilisateur is null || utilisateur.RolesDansLEcole(ecole).Count == 0)
        {
            return Result.Failure(IdentiteErrors.UtilisateurIntrouvable);
        }

        if (utilisateur.Id.Value == courant.RequireId())
        {
            return Result.Failure(IdentiteErrors.PropreCompte);
        }

        if (utilisateur.Attributions.Any(a => a.EstEnVigueur && a.Portee.Ecole != ecole))
        {
            return Result.Failure(IdentiteErrors.CompteDAutreEcole);
        }

        if (utilisateur.RolesDansLEcole(ecole).Any(a => a.Role is Role.Fondateur or Role.Directeur) && !courant.A(Roles.Fondateur))
        {
            return Result.Failure(IdentiteErrors.CompteDeDirection);
        }

        return Result.Success();
    }
}
