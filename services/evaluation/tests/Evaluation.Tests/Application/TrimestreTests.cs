using BuildingBlocks.Application.Abstractions;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Testing;
using Evaluation.Application.Bulletins.Commands.ApprecierBulletin;
using Evaluation.Application.Bulletins.Commands.GenererBulletinsClasse;
using Evaluation.Application.Bulletins.Commands.PublierBulletins;
using Evaluation.Application.Bulletins.Commands.ValiderBulletins;
using Evaluation.Application.Bulletins.Queries.AppreciationsClasse;
using Evaluation.Application.Bulletins.Queries.ObtenirBulletin;
using Evaluation.Application.Conseil.Commands.CloturerConseilDeClasse;
using Evaluation.Application.Conseil.Commands.EnregistrerDecisionsConseil;
using Evaluation.Application.Echanges;
using Evaluation.Application.Notes.Commands.CreerEvaluation;
using Evaluation.Application.Notes.Commands.PublierNotes;
using Evaluation.Application.Notes.Commands.SaisirNotes;
using Evaluation.Application.Programme.Commands.DefinirPlanEvaluation;
using V1 = Evaluation.Contracts.V1;
using static Evaluation.Tests.Application.Fakes.EvaluationDeTest;

namespace Evaluation.Tests.Application;

public sealed class TrimestreTests : IDisposable
{
    private static readonly Guid Annee = Guid.CreateVersion7();
    private static readonly Guid Classe = Guid.CreateVersion7();
    private static readonly Guid Trimestre = Guid.CreateVersion7();
    private static readonly Guid Afi = Guid.CreateVersion7();
    private static readonly Guid Kossi = Guid.CreateVersion7();

    private readonly ApplicationDeTest _app = Creer();
    private readonly Guid _professeur = Guid.CreateVersion7();

    public void Dispose() => _app.Dispose();

    [Fact]
    public async Task Des_notes_saisies_hors_ligne_aux_bulletins_publies_puis_au_conseil()
    {
        await Recevoir(new Scolarite.Contracts.V1.ClasseCreee(Classe, Annee, "Sixieme", null, "6e A", 40));
        await Recevoir(new Scolarite.Contracts.V1.EleveInscrit(Afi, Guid.CreateVersion7(), Classe, Annee, false, Maintenant));
        // Kossi revient d'une année précédente : réinscrit, il compte dans la classe comme un inscrit.
        await Recevoir(new Scolarite.Contracts.V1.EleveReinscrit(Kossi, Guid.CreateVersion7(), Classe, Annee, Maintenant));
        await Recevoir(new Rh.Contracts.V1.EnseignantAffecte(Guid.CreateVersion7(), Guid.CreateVersion7(), _professeur, Classe, "MATHS", Annee, Maintenant));
        _app.Utilisateur.Devient(Ecole, Roles.Censeur);
        (await _app.Envoyer(new DefinirPlanEvaluationCommand(Classe, [new MatiereSaisie("MATHS", "Mathématiques", 3)], 20, 30, 50))).IsSuccess.ShouldBeTrue();

        _app.Utilisateur.Devient(Ecole, Roles.Enseignant);
        _app.Utilisateur.Id = _professeur;
        var evaluation = (await _app.Envoyer(new CreerEvaluationCommand(Classe, "MATHS", Trimestre, TypeEvaluationDto.Composition, new DateOnly(2026, 12, 1)))).Value;
        var saisie = new SaisirNotesCommand(Guid.CreateVersion7(), Maintenant, evaluation, [new NoteSaisie(Afi, 15.5m), new NoteSaisie(Kossi, 12m)]);
        (await _app.Envoyer(saisie)).IsSuccess.ShouldBeTrue();
        (await _app.Envoyer(saisie)).IsSuccess.ShouldBeTrue();
        (await _app.Envoyer(new PublierNotesCommand(evaluation))).IsSuccess.ShouldBeTrue();
        _app.Publicateur.De<V1.NotesSaisies>().ShouldHaveSingleItem();
        _app.Publicateur.De<V1.NotesPubliees>().ShouldHaveSingleItem();

        _app.Utilisateur.Devient(Ecole, Roles.Censeur);
        (await _app.Envoyer(new GenererBulletinsClasseCommand(Classe, Trimestre))).Value.ShouldBe(2);
        (await _app.Envoyer(new GenererBulletinsClasseCommand(Classe, Trimestre))).Value.ShouldBe(0);
        var appreciation = new ApprecierBulletinCommand(Afi, Trimestre, [new AppreciationMatiereSaisie("MATHS", "Très bon trimestre"), new AppreciationMatiereSaisie("MATHS", " ")], "Félicitations");
        (await _app.Envoyer(appreciation)).IsSuccess.ShouldBeTrue();
        var lues = (await _app.Envoyer(new AppreciationsClasseQuery(Classe, Trimestre))).Value.Single(a => a.EleveId == Afi);
        (lues.Generale, lues.Matieres["MATHS"]).ShouldBe(("Félicitations", "Très bon trimestre"));
        (await _app.Envoyer(new ValiderBulletinsCommand(Classe, Trimestre))).Value.ShouldBe(2);
        (await _app.Envoyer(new PublierBulletinsCommand(Classe, Trimestre))).Value.ShouldBe(2);
        (await _app.Envoyer(appreciation)).IsFailure.ShouldBeTrue(); // bulletin verrouillé après validation

        var afi = _app.Publicateur.De<V1.BulletinPublie>().Single(b => b.EleveId == Afi);
        (afi.MoyenneCentiemes, afi.Rang, afi.Effectif).ShouldBe((1550, 1, 2));

        // PDF rendus après le commit, un par bulletin publié (réception rejouée sans effet).
        _app.Service<StockageEnMemoire>().Fichiers.ShouldBeEmpty();
        foreach (var publie in _app.Publicateur.De<V1.BulletinPublie>().ToList())
        {
            await Recevoir(publie);
            await Recevoir(publie);
        }

        _app.Service<StockageEnMemoire>().Fichiers.Count.ShouldBe(2);
        _app.Utilisateur.Devient(Ecole, Roles.Censeur);

        (await _app.Envoyer(new ObtenirBulletinQuery(Afi, Trimestre))).Value.Rang.ShouldBe(1);

        (await _app.Envoyer(new EnregistrerDecisionsConseilCommand(Classe, Trimestre, new DateOnly(2026, 12, 15), false, [new DecisionSaisie(Afi, TypeDecisionDto.Felicitations)]))).IsSuccess.ShouldBeTrue();
        _app.Publicateur.De<V1.DecisionConseilPrise>().ShouldBeEmpty();
        _app.Utilisateur.Devient(Ecole, Roles.Directeur);
        (await _app.Envoyer(new CloturerConseilDeClasseCommand(Classe, Trimestre))).IsSuccess.ShouldBeTrue();
        _app.Publicateur.De<V1.DecisionConseilPrise>().ShouldHaveSingleItem().Type.ShouldBe("Felicitations");
    }

    [Fact]
    public async Task Un_enseignant_non_affecte_ne_cree_pas_d_evaluation()
    {
        await Recevoir(new Scolarite.Contracts.V1.ClasseCreee(Classe, Annee, "Sixieme", null, "6e A", 40));
        _app.Utilisateur.Devient(Ecole, Roles.Enseignant);

        (await _app.Envoyer(new CreerEvaluationCommand(Classe, "MATHS", Trimestre, TypeEvaluationDto.Devoir, new DateOnly(2026, 12, 1)))).IsFailure.ShouldBeTrue();
    }

    private async Task Recevoir<T>(T evenement)
    {
        _app.Utilisateur.DevientSysteme(Ecole);
        var contexte = new IntegrationEventContext(Guid.CreateVersion7(), typeof(T).Name, 1, DateTime.UtcNow, Ecole, "test", "correlation");
        await _app.Service<IIntegrationEventHandler<T>>().HandleAsync(evenement, contexte, CancellationToken.None);
        await _app.Service<IUnitOfWork>().SaveChangesAsync(CancellationToken.None);
    }
}
