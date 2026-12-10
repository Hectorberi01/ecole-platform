using Evaluation.Domain.Notes;
using Evaluation.Tests.Domain.Builders;
using EvaluationNotee = Evaluation.Domain.Notes.Evaluation;

namespace Evaluation.Tests.Domain.Notes;

public sealed class EvaluationTests
{
    [Fact]
    public void Un_enseignant_non_affecte_ne_planifie_pas_d_evaluation()
    {
        EvaluationNotee.Planifier(
            Ecoles.LesEtoiles, EvaluationBuilder.SixiemeA, EvaluationBuilder.Maths, EvaluationBuilder.Trimestre1, TypeEvaluation.Devoir, new DateOnly(2026, 10, 5), Bareme.Sur20, Guid.CreateVersion7(), false).Error
            .ShouldBe(NotesErrors.EnseignantNonAffecte);
    }

    [Fact]
    public void Saisir_des_notes_leve_NotesSaisies()
    {
        var evaluation = EvaluationBuilder.Planifiee();

        evaluation.SaisirNotes(EvaluationBuilder.Enseignant, [(EvaluationBuilder.Afiavi, 14.5m), (EvaluationBuilder.Koffi, null)], Horloge.Au(2026, 10, 5)).IsSuccess.ShouldBeTrue();

        evaluation.Notes.Single(n => n.Id == EvaluationBuilder.Koffi).EstAbsent.ShouldBeTrue();
        evaluation.DomainEvents.ShouldHaveSingleItem().ShouldBeOfType<NotesSaisies>().NombreNotes.ShouldBe(2);
    }

    [Fact]
    public void Seul_l_enseignant_de_l_evaluation_saisit()
    {
        EvaluationBuilder.Planifiee().SaisirNotes(Guid.CreateVersion7(), [(EvaluationBuilder.Afiavi, 12m)], Horloge.Au(2026, 10, 5)).Error.ShouldBe(NotesErrors.PasLAuteur);
    }

    [Theory]
    [InlineData(21)]
    [InlineData(-1)]
    [InlineData(12.3)]
    public void Une_note_hors_bareme_ou_plus_fine_que_le_quart_de_point_est_refusee(decimal valeur)
    {
        EvaluationBuilder.Planifiee().SaisirNotes(EvaluationBuilder.Enseignant, [(EvaluationBuilder.Afiavi, valeur)], Horloge.Au(2026, 10, 5)).Error
            .ShouldBe(NotesErrors.NoteHorsBareme);
    }

    [Fact]
    public void Un_eleve_en_double_dans_la_saisie_est_refuse()
    {
        EvaluationBuilder.Planifiee().SaisirNotes(EvaluationBuilder.Enseignant, [(EvaluationBuilder.Afiavi, 12m), (EvaluationBuilder.Afiavi, 13m)], Horloge.Au(2026, 10, 5)).Error
            .ShouldBe(NotesErrors.EleveEnDouble);
    }

    [Fact]
    public void Corriger_une_note_trace_l_auteur_la_date_et_l_ancienne_valeur()
    {
        var evaluation = EvaluationBuilder.AvecNotes(TypeEvaluation.Devoir, 12m, 9m);

        evaluation.SaisirNotes(EvaluationBuilder.Enseignant, [(EvaluationBuilder.Afiavi, 13m)], Horloge.Au(2026, 10, 6)).IsSuccess.ShouldBeTrue();

        var trace = evaluation.Notes.Single(n => n.Id == EvaluationBuilder.Afiavi).Traces.ShouldHaveSingleItem();
        trace.Ancienne.ShouldBe(12m);
        trace.Nouvelle.ShouldBe(13m);
        trace.Auteur.ShouldBe(EvaluationBuilder.Enseignant);
    }

    [Fact]
    public void Publier_les_notes_leve_NotesPubliees()
    {
        var evaluation = EvaluationBuilder.AvecNotes(TypeEvaluation.Devoir, 12m, 9m);

        evaluation.Publier(Horloge.Au(2026, 10, 7)).IsSuccess.ShouldBeTrue();

        evaluation.Notes.ShouldAllBe(n => n.Etat == EtatNote.Publiee);
        evaluation.DomainEvents.ShouldHaveSingleItem().ShouldBeOfType<NotesPubliees>();
        evaluation.Publier(Horloge.Au(2026, 10, 7)).Error.ShouldBe(NotesErrors.DejaPubliee);
    }

    [Fact]
    public void Apres_validation_du_bulletin_la_saisie_directe_est_refusee()
    {
        var evaluation = EvaluationBuilder.AvecNotes(TypeEvaluation.Devoir, 12m, 9m);
        evaluation.Verrouiller();

        evaluation.SaisirNotes(EvaluationBuilder.Enseignant, [(EvaluationBuilder.Afiavi, 15m)], Horloge.Au(2026, 12, 20)).Error.ShouldBe(NotesErrors.NotesVerrouillees);
    }

    [Fact]
    public void Une_note_verrouillee_se_modifie_avec_l_accord_du_censeur_et_reste_tracee()
    {
        var evaluation = EvaluationBuilder.AvecNotes(TypeEvaluation.Devoir, 12m, 9m);
        evaluation.Verrouiller();
        var censeur = Guid.CreateVersion7();
        var demande = DemandeModificationNote.Demander(
            evaluation, EvaluationBuilder.Afiavi, 15m, EvaluationBuilder.Enseignant, MotifModification.Depuis("Erreur de report de la copie").Value, Horloge.Au(2026, 12, 20)).Value;

        evaluation.AppliquerModification(demande, Horloge.Au(2026, 12, 20)).Error
            .ShouldBe(NotesErrors.TransitionInterdite(StatutDemandeModification.EnAttente, StatutDemandeModification.Approuvee));
        demande.Approuver(censeur, Horloge.Au(2026, 12, 21)).IsSuccess.ShouldBeTrue();
        evaluation.AppliquerModification(demande, Horloge.Au(2026, 12, 21)).IsSuccess.ShouldBeTrue();

        var note = evaluation.Notes.Single(n => n.Id == EvaluationBuilder.Afiavi);
        note.Note!.Valeur.ShouldBe(15m);
        note.Traces.ShouldHaveSingleItem().Ancienne.ShouldBe(12m);
        demande.DomainEvents.Select(e => e.GetType()).ShouldBe([typeof(ModificationNoteDemandee), typeof(ModificationNoteApprouvee)]);
    }

    [Fact]
    public void Le_demandeur_n_approuve_pas_sa_propre_demande()
    {
        var evaluation = EvaluationBuilder.AvecNotes(TypeEvaluation.Devoir, 12m, 9m);
        evaluation.Verrouiller();
        var demande = DemandeModificationNote.Demander(
            evaluation, EvaluationBuilder.Afiavi, 15m, EvaluationBuilder.Enseignant, MotifModification.Depuis("Erreur de report de la copie").Value, Horloge.Au(2026, 12, 20)).Value;

        demande.Approuver(EvaluationBuilder.Enseignant, Horloge.Au(2026, 12, 20)).Error.ShouldBe(NotesErrors.AutoApprobation);
    }

    [Fact]
    public void Une_demande_n_a_pas_lieu_d_etre_avant_le_verrouillage()
    {
        var evaluation = EvaluationBuilder.AvecNotes(TypeEvaluation.Devoir, 12m, 9m);

        DemandeModificationNote.Demander(
            evaluation, EvaluationBuilder.Afiavi, 15m, EvaluationBuilder.Enseignant, MotifModification.Depuis("Erreur de report de la copie").Value, Horloge.Au(2026, 12, 20)).Error
            .ShouldBe(NotesErrors.PasVerrouillee);
    }
}
