using BuildingBlocks.Application.Lecture;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Persistence.Lecture;
using Identite.Application.Abstractions;
using Identite.Application.Autorisations;
using Identite.Application.Autorisations.Queries.ObtenirMesContextes;
using Identite.Application.Comptes.Queries.ListerInterlocuteurs;
using Identite.Application.Comptes.Queries.ListerUtilisateursEcole;
using Identite.Domain.Autorisations;
using Identite.Domain.Comptes;
using Identite.Domain.Tenants;

namespace Identite.Infrastructure.Persistence.ReadModels;

/// <summary>Lectures en SQL (Dapper) : contextes d'un compte, comptes d'une école.</summary>
internal sealed class LecteurIdentite(IdentiteDbContext db) : ILecteurIdentite
{
    public async Task<IReadOnlyList<ContexteDto>> ContextesAsync(Guid utilisateur, CancellationToken cancellationToken)
    {
        var lignes = await db.ListeAsync<LigneContexte>(
            """
            SELECT a.ecole_id, e.nom AS ecole, e.statut, a.role, a.etat
            FROM attributions_roles a JOIN ecoles e ON e.id = a.ecole_id
            WHERE a.utilisateur_id = @utilisateur AND a.etat <> 'Retiree'
            """,
            new { utilisateur },
            cancellationToken);
        return lignes
            .GroupBy(l => (l.EcoleId, l.Ecole, l.Statut))
            .Select(g => new ContexteDto(g.Key.EcoleId, g.Key.Ecole, g.Key.Statut == nameof(StatutEcole.Active), g.Select(l => NomRole(l.Role, l.Etat)).Distinct(StringComparer.Ordinal).ToList()))
            .OrderBy(c => c.Ecole, StringComparer.Ordinal)
            .ToList();
    }

    public async Task<IReadOnlyList<InterlocuteurDto>> InterlocuteursAsync(Guid ecole, CancellationToken cancellationToken)
    {
        var lignes = await db.ListeAsync<LigneInterlocuteur>(
            """
            SELECT u.id, u.nom, a.role
            FROM utilisateurs u JOIN attributions_roles a ON a.utilisateur_id = u.id
            WHERE a.ecole_id = @ecole AND a.etat = 'Active' AND u.statut <> 'Bloque'
              AND a.role IN ('Directeur', 'Censeur', 'Secretaire', 'Surveillant', 'Enseignant')
            """,
            new { ecole },
            cancellationToken);
        return lignes
            .GroupBy(l => l.Id)
            .Select(g => g.OrderBy(l => Array.IndexOf(OrdreInterlocuteurs, l.Role)).First())
            .OrderBy(l => Array.IndexOf(OrdreInterlocuteurs, l.Role))
            .ThenBy(l => l.Nom, StringComparer.Ordinal)
            .Select(l => new InterlocuteurDto(l.Id, l.Nom, NomsDeRoles.Nom(Enum.Parse<Role>(l.Role))))
            .ToList();
    }

    private static readonly string[] OrdreInterlocuteurs = ["Directeur", "Censeur", "Secretaire", "Surveillant", "Enseignant"];

    public async Task<Page<UtilisateurEcoleDto>> UtilisateursEcoleAsync(Guid ecole, string? recherche, string? role, Pagination pagination, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(pagination);
        var lignes = await db.ListeAsync<LigneUtilisateur>(
            """
            SELECT u.id, u.nom, u.telephone, u.email, u.statut, a.id AS attribution_id, a.role, a.etat, a.classe_id
            FROM utilisateurs u JOIN attributions_roles a ON a.utilisateur_id = u.id
            WHERE a.ecole_id = @ecole AND a.etat <> 'Retiree'
              AND (@recherche IS NULL OR u.nom LIKE N'%' + @recherche + N'%' OR u.telephone LIKE N'%' + @recherche + N'%' OR u.email LIKE N'%' + @recherche + N'%')
            ORDER BY u.nom, u.id
            """,
            new { ecole, recherche = string.IsNullOrWhiteSpace(recherche) ? null : recherche.Trim() },
            cancellationToken);
        var comptes = lignes
            .GroupBy(l => l.Id)
            .Select(g =>
            {
                var premiere = g.First();
                var roles = g.Select(l => new RoleDto(l.AttributionId, NomRole(l.Role, l.Etat), l.ClasseId)).ToList();
                return new UtilisateurEcoleDto(premiere.Id, premiere.Nom, premiere.Telephone, premiere.Email, premiere.Statut == nameof(StatutUtilisateur.Bloque), roles, premiere.Statut == nameof(StatutUtilisateur.Desactive));
            })
            .Where(u => role is null || u.Roles.Any(r => r.Role == role))
            .ToList();
        return new Page<UtilisateurEcoleDto>(comptes.Skip(pagination.Saut).Take(pagination.Taille).ToList(), comptes.Count, pagination.Page, pagination.Taille);
    }

    private static string NomRole(string role, string etat)
    {
        var valeur = Enum.Parse<Role>(role);
        return valeur == Role.Parent && etat == nameof(EtatAttribution.LectureSeule) ? Roles.ParentHistorique : NomsDeRoles.Nom(valeur);
    }

    private sealed record LigneContexte(Guid EcoleId, string Ecole, string Statut, string Role, string Etat);

    private sealed record LigneUtilisateur(Guid Id, string Nom, string? Telephone, string? Email, string Statut, Guid AttributionId, string Role, string Etat, Guid? ClasseId);

    private sealed record LigneInterlocuteur(Guid Id, string Nom, string Role);
}
