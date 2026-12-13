using BuildingBlocks.Application.Securite;
using Scolarite.Application.Abstractions;
using Scolarite.Domain.Eleves;

namespace Scolarite.Application.Eleves;

/// <summary>Un parent ne voit et ne décide que pour les élèves dont il est tuteur (compte lié par Identite).</summary>
internal sealed class AccesParent(ITuteurRepository tuteurs, IUtilisateurCourant courant)
{
    public async Task<bool> EstTuteurDeAsync(Eleve eleve, CancellationToken cancellationToken)
    {
        if (courant.Id is not { } utilisateur)
        {
            return false;
        }

        var siens = (await tuteurs.DuCompteAsync(utilisateur, cancellationToken)).Select(t => t.Id).ToHashSet();
        return eleve.Tuteurs.Any(t => siens.Contains(t.Id));
    }

    /// <summary>Vrai si l'utilisateur n'agit qu'en parent (aucun rôle du personnel). Un élève n'accède qu'à lui-même, par la portée du jeton.</summary>
    public bool AgitEnParent => !courant.AUnDe(Roles.Personnel) && (courant.A(Roles.Parent) || courant.A(Roles.ParentHistorique));
}
