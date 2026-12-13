using BuildingBlocks.Application.Lecture;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Testing;
using Scolarite.Application.Abstractions;
using Scolarite.Application.Eleves.Queries.ObtenirFicheEleve;
using Scolarite.Application.Eleves.Queries.RechercherEleves;
using Scolarite.Application.Inscriptions.Queries.ListerInscriptions;
using Scolarite.Application.Referentiel.Queries.ListerAnneesScolaires;
using Scolarite.Application.Referentiel.Queries.ListerClasses;
using Scolarite.Domain.Eleves;

namespace Scolarite.Tests.Application.Fakes;

/// <summary>Même résultat que les requêtes SQL (école courante), calculé sur les agrégats en mémoire.</summary>
public sealed class LecteurScolariteEnMemoire(
    IUtilisateurCourant courant,
    ElevesEnMemoire eleves,
    IdentitesEnMemoire identites,
    TuteursEnMemoire tuteurs,
    AnneesEnMemoire annees,
    ClassesEnMemoire classes,
    InscriptionsEnMemoire inscriptions) : ILecteurScolarite
{
    public Task<Page<EleveResumeDto>> RechercherElevesAsync(string? recherche, Guid? classe, Guid? annee, Pagination pagination, CancellationToken cancellationToken) =>
        Task.FromResult(eleves.Tous
            .Where(e => e.TenantId == courant.EcoleId)
            .Select(e => (Eleve: e, Inscription: inscriptions.Tous.Where(i => i.EleveId == e.Id && i.EstEnCours).MaxBy(i => i.DemandeeLe)))
            .Where(x => classe is null || x.Inscription?.ClasseId.Value == classe)
            .Where(x => annee is null || x.Inscription?.AnneeScolaireId.Value == annee)
            .Where(x => recherche is null
                || $"{x.Eleve.EtatCivil.Nom} {x.Eleve.EtatCivil.Prenoms} {x.Eleve.Matricule.Value}".Contains(recherche, StringComparison.OrdinalIgnoreCase))
            .OrderBy(x => x.Eleve.EtatCivil.Nom, StringComparer.Ordinal)
            .Select(x => new EleveResumeDto(
                x.Eleve.Id.Value, x.Eleve.Matricule.Value, x.Eleve.EtatCivil.Nom, x.Eleve.EtatCivil.Prenoms, NomClasse(x.Inscription), x.Eleve.Reinscription is not null,
                identites.Tous.Single(i => i.Id == x.Eleve.IdentiteEleveId).Identifiant.Valeur, x.Eleve.EtatCivil.Sexe.ToString(), x.Eleve.EtatCivil.DateNaissance,
                x.Eleve.EtatCivil.LieuNaissance, x.Inscription?.ClasseId.Value))
            .Paginer(pagination));

    public Task<IReadOnlyList<InscriptionDto>> InscriptionsAsync(Guid? annee, CancellationToken cancellationToken) =>
        Task.FromResult<IReadOnlyList<InscriptionDto>>(inscriptions.Tous
            .Where(i => i.TenantId == courant.EcoleId && (annee is null || i.AnneeScolaireId.Value == annee))
            .OrderByDescending(i => i.DemandeeLe)
            .Select(i => new InscriptionDto(i.Id.Value, i.EleveId.Value, i.ClasseId.Value, i.AnneeScolaireId.Value, i.Type.ToString(), i.Statut.ToString(), i.DemandeeLe, i.MotifAnnulation))
            .ToList());

    public Task<FicheEleveDto?> FicheEleveAsync(Guid eleve, CancellationToken cancellationToken)
    {
        var trouve = eleves.Tous.SingleOrDefault(e => e.Id == new EleveId(eleve) && e.TenantId == courant.EcoleId);
        if (trouve is null)
        {
            return Task.FromResult<FicheEleveDto?>(null);
        }

        var etat = trouve.EtatCivil;
        var liens = trouve.Tuteurs.Select(l =>
        {
            var t = tuteurs.Tous.Single(x => x.Id == l.Id);
            return new TuteurDto(t.Id.Value, t.Nom, t.Prenoms, t.Telephone.Numero, l.Lien.ToString(), l.EstContactPrincipal);
        }).ToList();
        var inscription = inscriptions.Tous.Where(i => i.EleveId == trouve.Id && i.EstEnCours).MaxBy(i => i.DemandeeLe);
        return Task.FromResult<FicheEleveDto?>(new FicheEleveDto(
            trouve.Id.Value,
            trouve.Matricule.Value,
            identites.Tous.Single(i => i.Id == trouve.IdentiteEleveId).Identifiant.Valeur,
            etat.Nom,
            etat.Prenoms,
            etat.Sexe.ToString(),
            etat.DateNaissance,
            etat.LieuNaissance,
            NomClasse(inscription),
            liens));
    }

    public Task<IReadOnlyList<ClasseDto>> ClassesAsync(Guid? annee, CancellationToken cancellationToken) =>
        Task.FromResult<IReadOnlyList<ClasseDto>>(classes.Tous
            .Where(c => c.TenantId == courant.EcoleId && (annee is null || c.AnneeScolaireId.Value == annee))
            .Select(c => new ClasseDto(
                c.Id.Value, c.AnneeScolaireId.Value, c.Niveau.ToString(), c.Serie?.ToString(), c.Nom.Valeur, c.Capacite.Valeur,
                inscriptions.Tous.Count(i => i.ClasseId == c.Id && i.EstEnCours), c.Statut.ToString()))
            .ToList());

    public Task<IReadOnlyList<AnneeScolaireDto>> AnneesScolairesAsync(CancellationToken cancellationToken) =>
        Task.FromResult<IReadOnlyList<AnneeScolaireDto>>(annees.Tous
            .Where(a => a.TenantId == courant.EcoleId)
            .OrderByDescending(a => a.Debut)
            .Select(a => new AnneeScolaireDto(
                a.Id.Value, a.Libelle.ToString(), a.Debut, a.Fin, a.Statut.ToString(),
                a.Periodes.OrderBy(p => p.Numero).Select(p => new PeriodeDto(p.Id.Value, p.Type.ToString(), p.Numero, p.Debut, p.Fin)).ToList()))
            .ToList());

    private string? NomClasse(Scolarite.Domain.Inscriptions.Inscription? inscription) =>
        inscription is null ? null : classes.Tous.Single(c => c.Id == inscription.ClasseId).Nom.Valeur;
}
