using BuildingBlocks.Application.Lecture;
using Identite.Application.Autorisations.Queries.ObtenirMesContextes;
using Identite.Application.Comptes.Queries.ListerUtilisateursEcole;

namespace Identite.Application.Abstractions;

/// <summary>Modèles de lecture (SQL, sans agrégat).</summary>
public interface ILecteurIdentite
{
    Task<IReadOnlyList<ContexteDto>> ContextesAsync(Guid utilisateur, CancellationToken cancellationToken);

    /// <summary>Utilisateurs ayant un rôle en vigueur dans l'école, triés par nom.</summary>
    Task<Page<UtilisateurEcoleDto>> UtilisateursEcoleAsync(Guid ecole, string? recherche, string? role, Pagination pagination, CancellationToken cancellationToken);
}
