using BuildingBlocks.Application.Securite;
using Evaluation.Application.Abstractions;
using Evaluation.Domain.Bulletins;

namespace Evaluation.Application.Bulletins.Queries.ObtenirBulletin;

internal static class BulletinsVisibles
{
    /// <summary>Sans rôle du personnel, seul le bulletin publié est visible.</summary>
    public static async Task<Bulletin?> TrouverAsync(IBulletinRepository bulletins, IUtilisateurCourant courant, Guid eleve, Guid periode, CancellationToken cancellationToken)
    {
        var bulletin = await bulletins.DeLEleveAsync(eleve, periode, cancellationToken);
        return bulletin is not null && (bulletin.Statut == StatutBulletin.Publie || courant.AUnDe(Roles.Personnel)) ? bulletin : null;
    }
}
