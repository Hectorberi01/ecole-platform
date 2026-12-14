using BuildingBlocks.Application.Lecture;
using Identite.Application.Autorisations.Queries.ObtenirMesContextes;
using Identite.Application.Comptes.Queries.ListerInterlocuteurs;
using Identite.Application.Comptes.Queries.ListerUtilisateursEcole;

namespace Identite.Application.Abstractions;

/// <summary>Modèles de lecture (SQL, sans agrégat).</summary>
public interface ILecteurIdentite
{
    Task<IReadOnlyList<ContexteDto>> ContextesAsync(Guid utilisateur, CancellationToken cancellationToken);

    /// <summary>Utilisateurs ayant un rôle en vigueur dans l'école, triés par nom.</summary>
    /// <summary>Direction, secrétariat, surveillance et enseignants actifs de l'école, par rôle puis par nom.</summary>
    Task<IReadOnlyList<InterlocuteurDto>> InterlocuteursAsync(Guid ecole, CancellationToken cancellationToken);

    Task<Page<UtilisateurEcoleDto>> UtilisateursEcoleAsync(Guid ecole, string? recherche, string? role, Pagination pagination, CancellationToken cancellationToken);
}
