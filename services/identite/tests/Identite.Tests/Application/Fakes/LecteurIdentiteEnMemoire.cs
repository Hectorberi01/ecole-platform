using BuildingBlocks.Application.Lecture;
using BuildingBlocks.Domain;
using BuildingBlocks.Testing;
using Identite.Application.Abstractions;
using Identite.Application.Autorisations;
using Identite.Application.Autorisations.Queries.ObtenirMesContextes;
using Identite.Application.Comptes.Queries.ListerInterlocuteurs;
using Identite.Application.Comptes.Queries.ListerUtilisateursEcole;
using Identite.Domain.Autorisations;
using Identite.Domain.Comptes;

namespace Identite.Tests.Application.Fakes;

/// <summary>Même résultat que les requêtes SQL, calculé sur les agrégats en mémoire.</summary>
public sealed class LecteurIdentiteEnMemoire(UtilisateursEnMemoire utilisateurs, EcolesEnMemoire ecoles) : ILecteurIdentite
{
    public Task<IReadOnlyList<ContexteDto>> ContextesAsync(Guid utilisateur, CancellationToken cancellationToken)
    {
        var compte = utilisateurs.Tous.Single(u => u.Id == new UtilisateurId(utilisateur));
        IReadOnlyList<ContexteDto> contextes = compte.Attributions
            .Where(a => a.EstEnVigueur && a.Portee.Ecole is not null)
            .GroupBy(a => a.Portee.Ecole!.Value)
            .Select(g =>
            {
                var ecole = ecoles.Tous.Single(e => e.Id == g.Key);
                return new ContexteDto(g.Key.Value, ecole.Nom.Valeur, ecole.EstActive, g.Select(NomsDeRoles.Nom).Distinct().ToList());
            })
            .OrderBy(c => c.Ecole, StringComparer.Ordinal)
            .ToList();
        return Task.FromResult(contextes);
    }

    public Task<IReadOnlyList<InterlocuteurDto>> InterlocuteursAsync(Guid ecole, CancellationToken cancellationToken)
    {
        Role[] ordre = [Role.Directeur, Role.Censeur, Role.Secretaire, Role.Surveillant, Role.Enseignant];
        IReadOnlyList<InterlocuteurDto> liste = utilisateurs.Tous
            .Where(u => !u.EstBloque)
            .Select(u => (Utilisateur: u, Role: u.RolesDansLEcole(new EcoleId(ecole)).Where(a => a.Etat == EtatAttribution.Active && ordre.Contains(a.Role)).Select(a => a.Role).OrderBy(r => Array.IndexOf(ordre, r)).FirstOrDefault(Role.Parent)))
            .Where(x => x.Role != Role.Parent)
            .OrderBy(x => Array.IndexOf(ordre, x.Role))
            .ThenBy(x => x.Utilisateur.Nom.Valeur, StringComparer.Ordinal)
            .Select(x => new InterlocuteurDto(x.Utilisateur.Id.Value, x.Utilisateur.Nom.Valeur, NomsDeRoles.Nom(x.Role)))
            .ToList();
        return Task.FromResult(liste);
    }

    public Task<Page<UtilisateurEcoleDto>> UtilisateursEcoleAsync(Guid ecole, string? recherche, string? role, Pagination pagination, CancellationToken cancellationToken)
    {
        var page = utilisateurs.Tous
            .Select(u => (Utilisateur: u, Roles: u.RolesDansLEcole(new EcoleId(ecole))))
            .Where(x => x.Roles.Count > 0)
            .Where(x => role is null || x.Roles.Any(a => NomsDeRoles.Nom(a) == role))
            .Where(x => recherche is null
                || x.Utilisateur.Nom.Valeur.Contains(recherche, StringComparison.OrdinalIgnoreCase)
                || (x.Utilisateur.Telephone?.Numero.Contains(recherche, StringComparison.Ordinal) ?? false)
                || (x.Utilisateur.Email?.Valeur.Contains(recherche, StringComparison.OrdinalIgnoreCase) ?? false))
            .OrderBy(x => x.Utilisateur.Nom.Valeur, StringComparer.Ordinal)
            .Select(x => new UtilisateurEcoleDto(
                x.Utilisateur.Id.Value,
                x.Utilisateur.Nom.Valeur,
                x.Utilisateur.Telephone?.Numero,
                x.Utilisateur.Email?.Valeur,
                x.Utilisateur.EstBloque,
                x.Roles.Select(a => new RoleDto(a.Id.Value, NomsDeRoles.Nom(a), a.Portee.Classe)).ToList()))
            .Paginer(pagination);
        return Task.FromResult(page);
    }
}
