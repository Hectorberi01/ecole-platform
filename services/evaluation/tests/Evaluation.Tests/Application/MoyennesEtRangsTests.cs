using BuildingBlocks.Application.Abstractions;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Testing;
using Evaluation.Application.Bulletins.Commands.GenererBulletinsClasse;
using Evaluation.Application.Bulletins.Commands.PublierBulletins;
using Evaluation.Application.Bulletins.Commands.ValiderBulletins;
using Evaluation.Application.Echanges;
using Evaluation.Application.Notes.Commands.CreerEvaluation;
using Evaluation.Application.Notes.Commands.PublierNotes;
using Evaluation.Application.Notes.Commands.SaisirNotes;
using Evaluation.Application.Programme.Commands.DefinirPlanEvaluation;
using Evaluation.Domain.Notes;
using static Evaluation.Tests.Application.Fakes.EvaluationDeTest;
using V1 = Evaluation.Contracts.V1;

namespace Evaluation.Tests.Application;

/// <summary>Moyennes pondérées (types d'évaluation puis coefficients), note absente et ex aequo, de la saisie au bulletin publié.</summary>
public sealed class MoyennesEtRangsTests : IDisposable
{
    private static readonly Guid Annee = Guid.CreateVersion7();
    private static readonly Guid Classe = Guid.CreateVersion7();
    private static readonly Guid Trimestre = Guid.CreateVersion7();
    private static readonly Guid Afi = Guid.CreateVersion7();
    private static readonly Guid Kossi = Guid.CreateVersion7();
    private static readonly Guid Yao = Guid.CreateVersion7();

    private readonly ApplicationDeTest _app = Creer();
    private readonly Guid _professeur = Guid.CreateVersion7();

    public void Dispose() => _app.Dispose();

    [Fact]
    public async Task Les_coefficients_les_poids_et_les_absences_donnent_les_moyennes_et_les_rangs_ex_aequo()
    {
        await Recevoir(new Scolarite.Contracts.V1.ClasseCreee(Classe, Annee, "Sixieme", null, "6e A", 40));
        foreach (var eleve in new[] { Afi, Kossi, Yao })
        {
            await Recevoir(new Scolarite.Contracts.V1.EleveInscrit(eleve, Guid.CreateVersion7(), Classe, Annee, false, Maintenant));
        }

        foreach (var matiere in new[] { "MATHS", "FRANCAIS" })
        {
            await Recevoir(new Rh.Contracts.V1.EnseignantAffecte(Guid.CreateVersion7(), Guid.CreateVersion7(), _professeur, Classe, matiere, Annee, Maintenant));
        }

        _app.Utilisateur.Devient(Ecole, Roles.Censeur);
        var matieres = new[] { new MatiereSaisie("MATHS", "Mathématiques", 3), new MatiereSaisie("FRANCAIS", "Français", 2) };
        (await _app.Envoyer(new DefinirPlanEvaluationCommand(Classe, matieres, 20, 30, 50))).IsSuccess.ShouldBeTrue();

        // Maths : devoir (poids 30) et composition (poids 50). Yao absent au devoir : seule sa composition compte.
        await Noter("MATHS", TypeEvaluation.Devoir, (Afi, 12m), (Kossi, 16m), (Yao, null));
        await Noter("MATHS", TypeEvaluation.Composition, (Afi, 14m), (Kossi, 10m), (Yao, 13m));
        await Noter("FRANCAIS", TypeEvaluation.Composition, (Afi, 11m), (Kossi, 12.5m), (Yao, 14m));

        _app.Utilisateur.Devient(Ecole, Roles.Censeur);
        (await _app.Envoyer(new GenererBulletinsClasseCommand(Classe, Trimestre))).Value.ShouldBe(3);
        (await _app.Envoyer(new ValiderBulletinsCommand(Classe, Trimestre))).Value.ShouldBe(3);
        (await _app.Envoyer(new PublierBulletinsCommand(Classe, Trimestre))).Value.ShouldBe(3);

        // Maths : Afi 13,25 ; Kossi 12,25 ; Yao 13. Générale (x3 et x2) : Afi 12,35 ; Kossi 12,35 ; Yao 13,40.
        var bulletins = _app.Publicateur.De<V1.BulletinPublie>().ToDictionary(b => b.EleveId);
        (bulletins[Yao].MoyenneCentiemes, bulletins[Yao].Rang).ShouldBe((1340, 1));
        (bulletins[Afi].MoyenneCentiemes, bulletins[Afi].Rang).ShouldBe((1235, 2));
        (bulletins[Kossi].MoyenneCentiemes, bulletins[Kossi].Rang).ShouldBe((1235, 2));
        bulletins.Values.ShouldAllBe(b => b.Effectif == 3);
    }

    private async Task Noter(string matiere, TypeEvaluation type, params (Guid Eleve, decimal? Note)[] notes)
    {
        _app.Utilisateur.Devient(Ecole, Roles.Enseignant);
        _app.Utilisateur.Id = _professeur;
        var evaluation = (await _app.Envoyer(new CreerEvaluationCommand(Classe, matiere, Trimestre, type.VersDto(), new DateOnly(2026, 11, 20)))).Value;
        var saisie = new SaisirNotesCommand(Guid.CreateVersion7(), Maintenant, evaluation, [.. notes.Select(n => new NoteSaisie(n.Eleve, n.Note))]);
        (await _app.Envoyer(saisie)).IsSuccess.ShouldBeTrue();
        (await _app.Envoyer(new PublierNotesCommand(evaluation))).IsSuccess.ShouldBeTrue();
    }

    private async Task Recevoir<T>(T evenement)
    {
        _app.Utilisateur.DevientSysteme(Ecole);
        var contexte = new IntegrationEventContext(Guid.CreateVersion7(), typeof(T).Name, 1, DateTime.UtcNow, Ecole, "test", "correlation");
        await _app.Service<IIntegrationEventHandler<T>>().HandleAsync(evenement, contexte, CancellationToken.None);
        await _app.Service<IUnitOfWork>().SaveChangesAsync(CancellationToken.None);
    }
}
