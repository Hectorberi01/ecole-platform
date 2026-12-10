using Evaluation.Domain.Bulletins;
using Evaluation.Domain.Calcul;
using Evaluation.Domain.Programme;
using Evaluation.Tests.Domain.Builders;

namespace Evaluation.Tests.Domain.Bulletins;

public sealed class BulletinTests
{
    private static readonly Guid Censeur = Guid.CreateVersion7();

    private static Bulletin Genere() =>
        Bulletin.Generer(
            Ecoles.LesEtoiles, EvaluationBuilder.Afiavi, EvaluationBuilder.SixiemeA, EvaluationBuilder.Trimestre1,
            [new LigneCalculee(EvaluationBuilder.Maths, "Mathématiques", Coefficient.Depuis(4).Value, Moyenne.FromValue(14m), new Rang(3, 42, false))],
            Moyenne.FromValue(13.25m), new Rang(5, 42, false)).Value;

    [Fact]
    public void Un_bulletin_sans_matiere_est_refuse()
    {
        Bulletin.Generer(Ecoles.LesEtoiles, EvaluationBuilder.Afiavi, EvaluationBuilder.SixiemeA, EvaluationBuilder.Trimestre1, [], null, null).Error.ShouldBe(BulletinsErrors.SansLigne);
    }

    [Fact]
    public void Valider_un_bulletin_le_verrouille_et_leve_BulletinValide()
    {
        var bulletin = Genere();
        bulletin.Apprecier(EvaluationBuilder.Maths, Appreciation.Depuis("Bon travail").Value).IsSuccess.ShouldBeTrue();

        bulletin.Valider(Censeur, Horloge.Au(2026, 12, 18)).IsSuccess.ShouldBeTrue();

        bulletin.DomainEvents.ShouldHaveSingleItem().ShouldBeOfType<BulletinValide>().ValidePar.ShouldBe(Censeur);
        bulletin.ApprecierGlobalement(Appreciation.Depuis("Trop tard").Value).Error.ShouldBe(BulletinsErrors.Verrouille);
    }

    [Fact]
    public void Publier_un_bulletin_valide_leve_BulletinPublie_avec_moyenne_et_rang()
    {
        var bulletin = Genere();
        bulletin.Valider(Censeur, Horloge.Au(2026, 12, 18)).IsSuccess.ShouldBeTrue();

        bulletin.Publier("bulletins/2026/t1/afiavi.pdf", Horloge.Au(2026, 12, 19)).IsSuccess.ShouldBeTrue();

        var evenement = bulletin.DomainEvents.OfType<BulletinPublie>().ShouldHaveSingleItem();
        evenement.MoyenneGenerale!.Valeur.ShouldBe(13.25m);
        evenement.Rang!.Position.ShouldBe(5);
    }

    [Fact]
    public void Publier_un_bulletin_non_valide_echoue()
    {
        Genere().Publier("bulletins/x.pdf", Horloge.Au(2026, 12, 19)).Error.ShouldBe(BulletinsErrors.TransitionInterdite(StatutBulletin.Brouillon, StatutBulletin.Publie));
    }

    [Fact]
    public void Apprecier_une_matiere_absente_du_bulletin_echoue()
    {
        Genere().Apprecier(CodeMatiere.Depuis("SVT").Value, Appreciation.Depuis("Bien").Value).Error.ShouldBe(BulletinsErrors.MatiereIntrouvable);
    }
}
