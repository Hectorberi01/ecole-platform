using Administratif.Domain.Examens;
using Administratif.Tests.Domain.Builders;

namespace Administratif.Tests.Domain.Examens;

public sealed class ExamenTests
{
    private static SessionExamen Bac() => SessionExamen.Ouvrir(Ecoles.LesEtoiles, TypeExamen.Bac, 2027, DateLimiteInscription.Le(new DateOnly(2027, 1, 31)));

    [Fact]
    public void Deposer_une_candidature_au_BAC_exige_la_terminale_et_une_serie()
    {
        var session = Bac();

        Candidature.Deposer(session, Guid.CreateVersion7(), "Premiere", "D", Horloge.Au(2027, 1, 10)).Error.ShouldBe(ExamensErrors.NiveauIncompatible);
        Candidature.Deposer(session, Guid.CreateVersion7(), "Terminale", null, Horloge.Au(2027, 1, 10)).Error.ShouldBe(ExamensErrors.SerieRequise);
        Candidature.Deposer(session, Guid.CreateVersion7(), "Terminale", "d", Horloge.Au(2027, 1, 10)).Value.Serie.ShouldBe("D");
    }

    [Fact]
    public void Apres_la_date_limite_aucune_candidature_n_est_deposee()
    {
        Candidature.Deposer(Bac(), Guid.CreateVersion7(), "Terminale", "C", Horloge.Au(2027, 2, 1)).Error.ShouldBe(ExamensErrors.InscriptionsCloses);
    }

    [Fact]
    public void Clore_la_liste_inscrit_les_candidatures_deposees_et_leve_CandidatsInscrits()
    {
        var session = Bac();
        var deposee = Candidature.Deposer(session, Guid.CreateVersion7(), "Terminale", "C", Horloge.Au(2027, 1, 10)).Value;
        var retiree = Candidature.Deposer(session, Guid.CreateVersion7(), "Terminale", "D", Horloge.Au(2027, 1, 10)).Value;
        retiree.Retirer().IsSuccess.ShouldBeTrue();

        session.CloreLaListe([deposee, retiree], Horloge.Au(2027, 2, 1)).IsSuccess.ShouldBeTrue();

        deposee.Statut.ShouldBe(StatutCandidature.Inscrite);
        session.DomainEvents.ShouldHaveSingleItem().ShouldBeOfType<CandidatsInscrits>().NombreCandidats.ShouldBe(1);
        Candidature.Deposer(session, Guid.CreateVersion7(), "Terminale", "C", Horloge.Au(2027, 1, 20)).Error.ShouldBe(ExamensErrors.InscriptionsCloses);
    }

    [Theory]
    [InlineData(16.5, true, "Tres bien")]
    [InlineData(12, true, "Assez bien")]
    [InlineData(9.75, false, null)]
    public void Le_resultat_donne_l_admission_et_la_mention(decimal moyenne, bool admis, string? mention)
    {
        var session = Bac();
        var candidature = Candidature.Deposer(session, Guid.CreateVersion7(), "Terminale", "C", Horloge.Au(2027, 1, 10)).Value;
        session.CloreLaListe([candidature], Horloge.Au(2027, 2, 1)).IsSuccess.ShouldBeTrue();

        candidature.EnregistrerResultat(moyenne, Horloge.Au(2027, 7, 20)).IsSuccess.ShouldBeTrue();

        var evenement = candidature.DomainEvents.ShouldHaveSingleItem().ShouldBeOfType<ResultatExamenEnregistre>();
        evenement.Admis.ShouldBe(admis);
        evenement.Mention.ShouldBe(mention);
    }

    [Fact]
    public void Un_resultat_ne_s_enregistre_que_pour_un_candidat_inscrit()
    {
        var candidature = Candidature.Deposer(Bac(), Guid.CreateVersion7(), "Terminale", "C", Horloge.Au(2027, 1, 10)).Value;

        candidature.EnregistrerResultat(12, Horloge.Au(2027, 7, 20)).Error
            .ShouldBe(ExamensErrors.TransitionInterdite(StatutCandidature.Deposee, StatutCandidature.Admise));
    }
}
