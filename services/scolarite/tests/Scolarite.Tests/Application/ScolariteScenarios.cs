using BuildingBlocks.Application.Abstractions;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain;
using BuildingBlocks.Testing;
using Scolarite.Application.Echanges;
using Scolarite.Application.Eleves.Commands.CreerEleve;
using Scolarite.Application.Eleves.Commands.RattacherTuteur;
using Scolarite.Application.Eleves;
using Scolarite.Application.Inscriptions.Commands.DemanderInscription;
using Scolarite.Application.Referentiel.Commands.CreerClasse;
using Scolarite.Application.Referentiel.Commands.OuvrirAnneeScolaire;
using Scolarite.Domain.Referentiel;

namespace Scolarite.Tests.Application;

/// <summary>Étapes communes : rentrée (directeur), puis élève, tuteur, inscription (secrétaire).</summary>
internal static class ScolariteScenarios
{
    public static async Task<Guid> Rentree(this ApplicationDeTest app, EcoleId ecole)
    {
        app.Utilisateur.Devient(ecole.Value, Roles.Directeur);
        var periodes = new[]
        {
            new PlagePeriode(new DateOnly(2026, 9, 1), new DateOnly(2026, 12, 18)),
            new PlagePeriode(new DateOnly(2027, 1, 4), new DateOnly(2027, 3, 26)),
            new PlagePeriode(new DateOnly(2027, 4, 6), new DateOnly(2027, 7, 15)),
        };
        var annee = (await app.Envoyer(new OuvrirAnneeScolaireCommand(new DateOnly(2026, 9, 1), new DateOnly(2027, 7, 15), TypePeriodeDto.Trimestre, periodes))).Value;
        var classe = (await app.Envoyer(new CreerClasseCommand(annee, NiveauDto.Sixieme, null, "6e A", 40))).Value;

        // La suite (élèves, tuteurs, inscriptions) est le travail du secrétariat.
        app.Utilisateur.Devient(ecole.Value, Roles.Secretaire);
        return classe;
    }

    public static async Task<EleveCreeDto> NouvelEleve(this ApplicationDeTest app, string prenoms = "Afi", string? telephoneTuteur = null) =>
        (await app.Envoyer(new CreerEleveCommand("Houngbédji", prenoms, SexeDto.Feminin, new DateOnly(2014, 3, 12), "Cotonou", telephoneTuteur))).Value;

    public static async Task<Guid> Tuteur(this ApplicationDeTest app, Guid eleve) =>
        (await app.Envoyer(new RattacherTuteurCommand(eleve, "Houngbédji", "Koffi", "0197000001", LienFamilialDto.Pere))).Value;

    public static async Task<Guid> Inscrire(this ApplicationDeTest app, Guid eleve, Guid classe) =>
        (await app.Envoyer(new DemanderInscriptionCommand(eleve, classe))).Value;

    /// <summary>Comme l'inbox : le handler puis l'enregistrement.</summary>
    public static async Task Recevoir<T>(this ApplicationDeTest app, T evenement, EcoleId ecole)
    {
        app.Utilisateur.DevientSysteme(ecole.Value);
        var contexte = new IntegrationEventContext(Guid.CreateVersion7(), typeof(T).Name, 1, DateTime.UtcNow, ecole.Value, "test", "correlation");
        await app.Service<IIntegrationEventHandler<T>>().HandleAsync(evenement, contexte, CancellationToken.None);
        await app.Service<IUnitOfWork>().SaveChangesAsync(CancellationToken.None);
    }
}
